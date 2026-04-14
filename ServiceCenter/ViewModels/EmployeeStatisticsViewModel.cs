namespace ServiceCenter.ViewModels
{
    public class EmployeeStatisticsViewModel
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int Admins { get; set; }
        public int Managers { get; set; }
        public int Engineers { get; set; }
        public int Warehouse { get; set; }
        public int RecentlyActive { get; set; }
    }
}