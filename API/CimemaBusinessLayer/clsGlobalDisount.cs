using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static clsDiscountData;

namespace CinemaBusinessLayer
{
    public class clsGlobalDiscount:clsDiscount 
    {


        public override short DiscountType { get => 1; }

        static public clsGlobalDiscount Find(int DiscountID)
        {
            clsDiscountData.DiscountDTO DTO = clsDiscountData.Find(DiscountID);

            if (DTO != null && DTO.DiscountType == 1)
            {
                return new clsGlobalDiscount(DTO);
            }
            else return null;
        }
        private clsGlobalDiscount(DiscountDTO DTO)
        {
            _Mode = enMode.Update;
            this.DiscountID = DTO.DiscountID;
            base.CopyFromDTO(DTO);

        }

        public clsGlobalDiscount()
        {
            _Mode = enMode.AddNew;
        }



    }
}
