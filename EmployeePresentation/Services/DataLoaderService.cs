using Businesslayer;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.Services
{
    public partial class DataLoaderService
    {
        //public readonly EquipmentController _equipmentController;
        //public readonly MemberController _memberController;
        //public readonly EquipmentLoanController _equipmentLoanController;
        //public readonly CoachController _coachController;
        //public readonly TrainingSessionController _trainingSessionController;
        //public readonly ParticipationController _participationController;
        public readonly LoginController _loginController;
        public DataLoaderService()
        {
            //_equipmentController = ControllerLoaderService._equipmentController;
            //_memberController = ControllerLoaderService._memberController;
            //_equipmentLoanController = ControllerLoaderService._equipmentLoanController;
            //_coachController = ControllerLoaderService._coachController;
            //_trainingSessionController = ControllerLoaderService._trainingSessionController;
            //_participationController = ControllerLoaderService._participationController;
            _loginController = ControllerLoaderService._loginController;
        }

        /// <summary>
        /// Lägger till, uppdaterar eller tar bort en entitet i databasen.
        /// </summary>
        /// <typeparam name="T">Typen av entitet som ska hanteras.</typeparam>
        /// <param name="entity">Entiteten som ska läggas till, uppdateras eller tas bort.</param>
        /// <param name="isUpdate">Anger om operationen är en uppdatering (true) eller inte (false).</param>
        /// <param name="isRemove">Anger om operationen är en borttagning (1) eller inte (0).</param>
        //public void AddOrUpdateOrRemove<T>(T entity, bool isUpdate = false, int isRemove = 0)
        //{
        //    #region "Add, Update, Remove | Member"
        //    if (entity is Member member)
        //    {
        //        if (!string.IsNullOrWhiteSpace(member.FirstName) &&
        //            !string.IsNullOrWhiteSpace(member.LastName) &&
        //            !string.IsNullOrWhiteSpace(member.UserName) &&
        //            !string.IsNullOrWhiteSpace(member.Password) &&
        //            !string.IsNullOrWhiteSpace(member.Email) &&
        //            !string.IsNullOrWhiteSpace(member.PhoneNumber))
        //        {
        //            if (isUpdate)
        //            {
        //                _memberController.UpdateMember(member);
        //                MessageBox.Show($"Member: {member.FirstName} {member.LastName} has been updated");
        //            }
        //            else if (!isUpdate && isRemove == 1)
        //            {
        //                _memberController.RemoveMember(member);
        //                MessageBox.Show($"Member: {member.FirstName} {member.LastName} has been removed");
        //            }
        //            else
        //            {
        //                _memberController.AddMember(member);
        //                MessageBox.Show($"Member: {member.FirstName} {member.LastName} has been added");
        //            }
        //            /* I föregående kod kallades LoadData metoden här. 
        //             * Det bryter mot Single Responsibility Principle (SRP) 
        //             * och därmed tog vi beslutet att kalla på metoderna 
        //             * separat i respektive vy.*/
        //        }
        //        else
        //        {
        //            MessageBox.Show("All input fields are required");
        //        }
        //    }
        //    #endregion
        //    else if (entity is Coach coach)
        //    {
        //        if (!string.IsNullOrWhiteSpace(coach.FirstName) &&
        //            !string.IsNullOrWhiteSpace(coach.LastName) &&
        //            !string.IsNullOrWhiteSpace(coach.UserName) &&
        //            !string.IsNullOrWhiteSpace(coach.Password) &&
        //            !string.IsNullOrWhiteSpace(coach.Specialization))
        //        {
        //            _coachController.AddCoach(coach);
        //            MessageBox.Show($"Coach: {coach.FirstName} {coach.LastName} has been added");
        //        }
        //        else
        //        {
        //            MessageBox.Show("All input fields are required");
        //        }
        //    }
        //    #region "Add, Update, Remove | Equipment"
        //    else if (entity is Equipment equipment)
        //    {
        //        if (!string.IsNullOrWhiteSpace(equipment.EquipmentName) &&
        //            !string.IsNullOrWhiteSpace(equipment.EquipmentCondition) &&
        //            !string.IsNullOrWhiteSpace(equipment.Category) &&
        //            !string.IsNullOrWhiteSpace(equipment.Quantity.ToString()))
        //        {
        //            if (isUpdate)
        //            {
        //                _equipmentController.UpdateEquipment(equipment);
        //                MessageBox.Show($"Equipment: {equipment.EquipmentName} ({equipment.Category}) has been updated");
        //            }
        //            else if (!isUpdate && isRemove == 1)
        //            {
        //                _equipmentController.RemoveEquipment(equipment);
        //                MessageBox.Show($"Equipment: {equipment.EquipmentName} ({equipment.Category}) has been removed");
        //            }
        //            else
        //            {
        //                _equipmentController.AddEquipment(equipment);
        //                MessageBox.Show($"Equipment: {equipment.EquipmentName} ({equipment.Category}) has been added");
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("All input fields are required");
        //        }
        //    }
        //    #endregion
        //    #region "Add or update or remove | TrainingSession"
        //    else if (entity is TrainingSession trainingSession)
        //    {
        //        if (!string.IsNullOrWhiteSpace(trainingSession.ActivityName) &&
        //            !string.IsNullOrWhiteSpace(trainingSession.Location))
        //        {
        //            if (isUpdate)
        //            {
        //                _trainingSessionController.UpdateTrainingSession(trainingSession);
        //                MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been updated");
        //            }
        //            else if (!isUpdate && isRemove == 1)
        //            {
        //                _trainingSessionController.RemoveTrainingSession(trainingSession);
        //                MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been removed");
        //            }
        //            else
        //            {
        //                _trainingSessionController.AddTrainingSessions(trainingSession);
        //                MessageBox.Show($"Training Session: {trainingSession.TrainingSessionId} has been added");
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("All input fields are required");
        //            return;
        //        }
        //    }
        //    #endregion
        //    #region "Add or remove | EquipmentLoan"
        //    else if (entity is EquipmentLoan equipmentLoan)
        //    {
        //        if (isRemove == 1)
        //        {
        //            _equipmentLoanController.RemoveEquipmentLoan(equipmentLoan);
        //            MessageBox.Show($"Equipment: {equipmentLoan.EquipmentId} has been checked out");
        //        }
        //        else
        //        {
        //            _equipmentLoanController.AddEquipmentLoan(equipmentLoan);
        //            MessageBox.Show($"Equipment: {equipmentLoan.EquipmentId} has been checked in");
        //        }
        //    }
        //    #endregion
        //    #region "Add or remove | Participation"
        //    else if (entity is Participation participation)
        //    {
        //        if (isRemove == 1)
        //        {
        //            _participationController.RemoveParticipation(participation);
        //        }
        //        else
        //        {
        //            _participationController.AddParticipation(participation);
        //        }
        //    }
        //    #endregion
            
        //}
    }
}
