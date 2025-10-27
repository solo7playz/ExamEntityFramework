using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamEntityFramework.Entities
{
    public class Order
    {
        public int Order_Id { get; set; }
        public DayOfWeek OrderDate { get; set; }
        #region Smth
        public Customer customer { get; set; }
        #endregion
    }
}
