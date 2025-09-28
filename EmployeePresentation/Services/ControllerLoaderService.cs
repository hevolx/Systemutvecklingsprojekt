using Businesslayer;

namespace EmployeePresentation.Services
{
    public static partial class ControllerLoaderService
    {
        //internal static readonly EquipmentController _equipmentController;
        //internal static readonly MemberController _memberController;
        //internal static readonly EquipmentLoanController _equipmentLoanController;
        //internal static readonly CoachController _coachController;
        //internal static readonly TrainingSessionController _trainingSessionController;
        //internal static readonly ParticipationController _participationController;
        internal static readonly LoginController _loginController;

        static ControllerLoaderService()
        {
            //_equipmentController = new EquipmentController();
            //_memberController = new MemberController();
            //_equipmentLoanController = new EquipmentLoanController();
            //_coachController = new CoachController();
            //_trainingSessionController = new TrainingSessionController();
            //_participationController = new ParticipationController();
            _loginController = new LoginController();
        }
    }
}
