using System;

namespace WSUniversalLib
{
    public class Class1
    {
        public int GetQuantityForOrder(
            int categoryId,
            int supplierId,
            int count,
            float price,
            float discount)
        {
            if (categoryId < 1 || categoryId > 3)
                return -1;

            if (supplierId < 1 || supplierId > 2)
                return -1;

            if (count <= 0 || price <= 0)
                return -1;

            if (float.IsNaN(price) || float.IsInfinity(price))
                return -1;

            if (float.IsNaN(discount) || float.IsInfinity(discount))
                return -1;

            if (discount < 0 || discount > 100)
                return -1;

            float categoryCoefficient;

            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15f;
                    break;

                case 2:
                    categoryCoefficient = 1.4f;
                    break;

                case 3:
                    categoryCoefficient = 2.05f;
                    break;

                default:
                    return -1;
            }

            float supplierLoss;

            switch (supplierId)
            {
                case 1:
                    supplierLoss = 0.003f;
                    break;

                case 2:
                    supplierLoss = 0.0012f;
                    break;

                default:
                    return -1;
            }

            double quantity =
                count * price * (1 - discount / 100.0)
                * categoryCoefficient / (1 - supplierLoss);

            if (double.IsNaN(quantity) ||
                double.IsInfinity(quantity) ||
                quantity > int.MaxValue)
                return -1;

            return (int)Math.Ceiling(quantity);
        }
    }
}
