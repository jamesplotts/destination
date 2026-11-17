using System;
using System.Linq;
using HarmonyLib;
using Model;
using Model.Ops;
using RollingStock;
using UI;
using UI.CarInspector;
using UI.ContextMenu;

namespace Destination
{
    // A Destination item in a car's right-click menu. The game builds that menu in
    // CarPickable.HandleShowContextMenu and finishes with ContextMenu.Show, so the car is
    // noted on the way in and the item added just before the menu is shown.
    [HarmonyPatch(typeof(CarPickable), "HandleShowContextMenu")]
    internal static class CarMenu
    {
        private static Car _car;

        private static void Prefix(Car car) => _car = car;

        private static void Finalizer() => _car = null;

        [HarmonyPatch(typeof(ContextMenu), nameof(ContextMenu.Show))]
        private static class BeforeShow
        {
            private static void Prefix(ContextMenu __instance)
            {
                Car car = _car;
                _car = null;
                if (car == null)
                    return;
                try
                {
                    if (TryGetJump(car, out string where, out Action jump))
                        __instance.AddButton(ContextMenuQuadrant.General, "Destination", SpriteName.Locate, jump);
                    else if (where != null)
                        ModEntry.Log?.Info("Destination: " + car.DisplayName + " is bound for " + where + ", which has no track to show.");
                }
                catch (Exception ex)
                {
                    ModEntry.Log?.Error("Destination: couldn't find where " + car.DisplayName + " is bound: " + ex.Message);
                }
            }
        }

        // Where the car is bound: its waybill's destination (which the game also sets from the
        // car's When Empty / When Loaded choice, and for a sale), or failing that its repair
        // destination. A destination that's another car ("coupled to") follows that car.
        private static bool TryGetJump(Car car, out string where, out Action jump)
        {
            where = null;
            jump = null;
            OpsController ops = OpsController.Shared;
            if (ops == null)
                return false;
            OpsCarPosition destination;
            Waybill? waybill = car.GetWaybill(ops);
            if (waybill.HasValue)
                destination = waybill.Value.Destination;
            else if (car.TryGetOverrideDestination(OverrideDestination.Repair, ops, out (OpsCarPosition position, string tag)? repair) && repair.HasValue)
                destination = repair.Value.position;
            else
                return false;

            where = destination.DisplayName;
            if (CoupledToDestination.TryGetCoupledToDestination(destination.Identifier, out string targetId, out _))
            {
                jump = () =>
                {
                    if (TrainController.Shared.TryGetCarForId(targetId, out Car target))
                        CameraSelector.shared.FollowCar(target);
                };
                return true;
            }
            var place = new OpsCarPositionDisplayable(destination);
            if (!place.TrackSpans.Any())
                return false;
            jump = () => CameraSelector.shared.ZoomToPoint(place.CenterPoint);
            return true;
        }
    }
}
