using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamEntityFramework.Entities
{
    public class OrderItem
    {
        public int OrderItem_Id { get; set; }
        public int Quantity { get; set; }
        #region Smth
        public List<int> Order_Id { get; set; }
        public List<int> Product_Id { get; set; }
        #endregion
    }
}
