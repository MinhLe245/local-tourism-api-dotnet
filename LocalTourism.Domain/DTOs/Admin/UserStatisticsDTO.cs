using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Admin
{
    public class UserStatisticsDTO
    {
        public class UserStatisticsDto
        {
            public UserGroupStatisticsDto Customer { get; set; } = new();
            public UserGroupStatisticsDto Business { get; set; } = new();
            public List<UserStatisticsChartDto> OverviewChart { get; set; } = new();
            public List<UserMonthlyRegistrationDto> MonthlyRegistrations { get; set; } = new();
        }

        public class UserGroupStatisticsDto
        {
            public string RoleName { get; set; } = string.Empty;
            public int TotalUsers { get; set; }
            public int NewUsersThisMonth { get; set; }
            public int ActiveUsers { get; set; }
            public int InactiveUsers { get; set; }
        }

        public class UserStatisticsChartDto
        {
            public string Label { get; set; } = string.Empty;
            public int Customer { get; set; }
            public int Business { get; set; }
        }

        public class UserMonthlyRegistrationDto
        {
            public int Month { get; set; }
            public string Label { get; set; } = string.Empty;
            public int Customer { get; set; }
            public int Business { get; set; }
        }
    }
}
