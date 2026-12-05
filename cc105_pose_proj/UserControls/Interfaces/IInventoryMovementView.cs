using cc105_pose_proj.Models;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface IInventoryMovementView
    {
        List<InventoryMovement> AllMovement { set; }

        event EventHandler? BackRequest;
    }
}
