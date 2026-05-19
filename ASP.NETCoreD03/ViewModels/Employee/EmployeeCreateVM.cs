using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASP.NETCoreD03.ViewModels.Employee
{
    public class EmployeeCreateVM
    {
        #region Get From User
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        #endregion

        #region Send To User
        public List<SelectListItem> Departments { get; set; } = new List<SelectListItem>();
        #endregion
    }
}
