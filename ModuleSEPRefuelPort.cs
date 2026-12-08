// ============================================================================
//  ModuleSEPRefuelPort
//
//  One-way cryogenic propellant transfer between docked SEP vehicles.
//
//  Stock KSP moves resources by hand in the transfer panel, instantly and with
//  no mixture discipline. A Starship tanker moves hundreds of tonnes, so that
//  panel is unusable for the job this mod exists for. This module keeps the
//  methane : oxidiser ratio fixed while fuel flows at a rate you can watch and
//  time-warp through.
//
//  Mixture ratio
//  -------------
//  SEPLMOX uses 1.875 units of LqdMethane and 0.625 units of Oxidizer per unit
//  of volume, i.e. exactly 3 : 1. The oxidiser rate is derived from the methane
//  rate, and if either side runs short of supply or space the whole transfer
//  scales down instead of drifting off-ratio.
//
//  Operation
//  ---------
//    "Fill this vessel"  - the partner feeds this vessel
//    "Drain this vessel" - this vessel feeds the partner
//    "Stop transfer"     - explicit stop, no toggle surprises
//
//  The transfer runs from OnFixedUpdate and uses TimeWarp.fixedDeltaTime, so
//  it follows time warp: a full BL-3 core takes about ten minutes at 1x and
//  about one minute at 10x.
// ============================================================================

using UnityEngine;

namespace StarshipExpansionProject.Modules
{
    // VesselModule drives the ports: PartModule.OnFixedUpdate is not reliably
    // invoked for parts, so the vessel itself ticks every refuel port instead.
    public class SEPRefuelDriver : VesselModule
    {
        private float timer;

        private void FixedUpdate()
        {
            timer += TimeWarp.fixedDeltaTime;
            if (timer < 0.25f) return;
            float dt = timer;
            timer = 0f;

            if (vessel == null || vessel.parts == null || !vessel.loaded) return;

            for (int i = 0; i < vessel.parts.Count; i++)
            {
                Part p = vessel.parts[i];
                if (p == null || p.Modules == null) continue;

                for (int j = 0; j < p.Modules.Count; j++)
                {
                    ModuleSEPRefuelPort port = p.Modules[j] as ModuleSEPRefuelPort;
                    if (port != null) port.Tick(dt);
                }
            }
        }
    }
    public class ModuleSEPRefuelPort : PartModule
    {
        // ---- mixture -------------------------------------------------------

        [KSPField] public string methaneResource = "LqdMethane";
        [KSPField] public string oxidizerResource = "Oxidizer";
        [KSPField] public float methaneRatio = 3f;
        [KSPField] public float oxidizerRatio = 1f;

        // ---- rate ----------------------------------------------------------

        [KSPField] public float methanePerSecond = 260f;   // units/s of methane
        [KSPField] public float spinUpSeconds = 2f;
        [KSPField] public float boilOffPercent = 0f;

        // ---- state ---------------------------------------------------------

        [KSPField(isPersistant = false, guiActive = true, guiName = "#LOC_SEP_refuel_state")]
        public string debugState = "idle";

        [KSPField(isPersistant = false, guiActive = true, guiName = "#LOC_SEP_refuel_rate")]
        public string debugRate = "-";

        [KSPField(isPersistant = false, guiActive = true, guiName = "#LOC_SEP_refuel_partner")]
        public string debugPartner = "-";

        [KSPField(isPersistant = false, guiActive = true, guiName = "#LOC_SEP_refuel_mixture")]
        public string debugMixture = "-";

        // ---- runtime -------------------------------------------------------

        private const int DirectionNone = 0;
        private const int DirectionFill = 1;
        private const int DirectionDrain = 2;

        private ModuleDockingNode dock;
        private int direction = DirectionNone;
        private float rampUp;

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            dock = part.FindModuleImplementing<ModuleDockingNode>();
        }

        // Called by SEPRefuelDriver four times a second. Making this a plain
        // method (instead of OnFixedUpdate) also keeps it callable from tests.
        public void Tick(float dt)
        {
            Vessel partner = PartnerVessel();
            debugPartner = partner == null ? "-" : partner.vesselName;

            if (partner == null)
            {
                debugState = "not docked";
                debugRate = "-";
                rampUp = 0f;
                return;
            }

            if (direction == DirectionNone)
            {
                debugState = "idle";
                debugRate = "-";
                return;
            }

            rampUp = Mathf.MoveTowards(rampUp, 1f, dt / Mathf.Max(0.1f, spinUpSeconds));

            Vessel source = direction == DirectionFill ? partner : vessel;
            Vessel receiver = direction == DirectionFill ? vessel : partner;

            float moved = Transfer(source, receiver, dt, rampUp);

            debugState = moved > 0.001f
                ? (direction == DirectionFill ? "filling" : "draining")
                : "blocked";

            debugRate = (methanePerSecond * rampUp).ToString("F1") + " CH4 / "
                      + (methanePerSecond * rampUp * oxidizerRatio / methaneRatio).ToString("F1")
                      + " OX  u/s";
        }

        private float Transfer(Vessel source, Vessel receiver, float dt, float ramp)
        {
            if (source == null || receiver == null || ramp <= 0.001f) return 0f;

            double methaneWanted = methanePerSecond * ramp * dt;
            if (methaneWanted <= 0.0) return 0f;

            double methaneAvailable = AmountOf(source, methaneResource);
            double oxidizerAvailable = AmountOf(source, oxidizerResource);
            double methaneSpace = SpaceOf(receiver, methaneResource);
            double oxidizerSpace = SpaceOf(receiver, oxidizerResource);

            double methaneLimit = Min4(methaneWanted, methaneAvailable, methaneSpace,
                                       oxidizerSpace * methaneRatio / oxidizerRatio);
            if (methaneLimit <= 0.0) return 0f;

            double oxidizerAmount = methaneLimit * oxidizerRatio / methaneRatio;
            double oxidizerLimit = Mathf.Min((float)oxidizerAmount, (float)oxidizerAvailable);
            if (oxidizerLimit < oxidizerAmount)
            {
                methaneLimit *= oxidizerLimit / oxidizerAmount;
                oxidizerAmount = oxidizerLimit;
            }
            if (methaneLimit <= 0.0) return 0f;

            double deliveredMethane = methaneLimit * (1.0 - boilOffPercent);
            double deliveredOxidizer = oxidizerAmount * (1.0 - boilOffPercent);

            Take(source, methaneResource, methaneLimit);
            Take(source, oxidizerResource, oxidizerAmount);
            Give(receiver, methaneResource, deliveredMethane);
            Give(receiver, oxidizerResource, deliveredOxidizer);

            debugMixture = "CH4 " + deliveredMethane.ToString("F1")
                         + " / OX " + deliveredOxidizer.ToString("F1");

            return (float)deliveredMethane;
        }

        private static double Min4(double a, double b, double c, double d)
        {
            double m = a;
            if (b < m) m = b;
            if (c < m) m = c;
            if (d < m) m = d;
            return m;
        }

        private static double AmountOf(Vessel v, string resName)
        {
            double total = 0.0;
            for (int i = 0; i < v.parts.Count; i++)
            {
                Part p = v.parts[i];
                if (p == null || p.Resources == null) continue;
                for (int j = 0; j < p.Resources.Count; j++)
                {
                    PartResource r = p.Resources[j];
                    if (r.resourceName == resName) total += r.amount;
                }
            }
            return total;
        }

        private static double SpaceOf(Vessel v, string resName)
        {
            double total = 0.0;
            for (int i = 0; i < v.parts.Count; i++)
            {
                Part p = v.parts[i];
                if (p == null || p.Resources == null) continue;
                for (int j = 0; j < p.Resources.Count; j++)
                {
                    PartResource r = p.Resources[j];
                    if (r.resourceName == resName) total += r.maxAmount - r.amount;
                }
            }
            return total;
        }

        private static void Take(Vessel v, string resName, double units)
        {
            double remaining = units;
            for (int i = 0; i < v.parts.Count && remaining > 0.0001; i++)
            {
                Part p = v.parts[i];
                if (p == null || p.Resources == null) continue;
                for (int j = 0; j < p.Resources.Count && remaining > 0.0001; j++)
                {
                    PartResource r = p.Resources[j];
                    if (r.resourceName != resName) continue;
                    double take = Mathf.Min((float)r.amount, (float)remaining);
                    if (take > 0.0) { r.amount -= take; remaining -= take; }
                }
            }
        }

        private static void Give(Vessel v, string resName, double units)
        {
            double remaining = units;
            for (int i = 0; i < v.parts.Count && remaining > 0.0001; i++)
            {
                Part p = v.parts[i];
                if (p == null || p.Resources == null) continue;
                for (int j = 0; j < p.Resources.Count && remaining > 0.0001; j++)
                {
                    PartResource r = p.Resources[j];
                    if (r.resourceName != resName) continue;
                    double space = r.maxAmount - r.amount;
                    double put = Mathf.Min((float)space, (float)remaining);
                    if (put > 0.0) { r.amount += put; remaining -= put; }
                }
            }
        }

        private Vessel PartnerVessel()
        {
            if (dock == null) dock = part.FindModuleImplementing<ModuleDockingNode>();
            if (dock == null || dock.otherNode == null) return null;
            Vessel other = dock.otherNode.vessel;
            if (other == null || other == vessel) return null;
            return other;
        }

        // ---- UI ------------------------------------------------------------

        [KSPEvent(guiActive = true, guiActiveUnfocused = true, unfocusedRange = 10f,
                  guiName = "#LOC_SEP_refuel_fill")]
        public void FillThisVessel()
        {
            direction = DirectionFill;
            rampUp = 0f;
        }

        [KSPEvent(guiActive = true, guiActiveUnfocused = true, unfocusedRange = 10f,
                  guiName = "#LOC_SEP_refuel_drain")]
        public void DrainThisVessel()
        {
            direction = DirectionDrain;
            rampUp = 0f;
        }

        [KSPEvent(guiActive = true, guiActiveUnfocused = true, unfocusedRange = 10f,
                  guiName = "#LOC_SEP_refuel_stop")]
        public void StopTransfer()
        {
            direction = DirectionNone;
            rampUp = 0f;
            debugState = "idle";
            debugRate = "-";
        }
    }
}


