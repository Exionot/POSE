using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls;
using cc105_pose_proj.UserControls.Interfaces;

namespace cc105_pose_proj.Presenters
{
    public class InventoryMovementViewPresenter
    {
        private readonly IInventoryMovementView _view;
        private readonly INavigator _nav;
        private readonly IInventoryMovementService _movementService;

        public InventoryMovementViewPresenter(
            IInventoryMovementView view,
            INavigator nav,
            IInventoryMovementService movementService
            )
        {
            _view = view;
            _nav = nav;
            _movementService = movementService;

            _view.BackRequest += (_, _) => _nav.NavigateTo<Home>();

            LoadData();
        }

        private void LoadData()
        {
            _view.AllMovement = _movementService.GetMovements();
        }
    }
}
