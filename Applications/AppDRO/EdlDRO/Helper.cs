using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    public class DrogPricesHelper
    {
        #region GetBaseCostColor
        public static string GetBaseCostColor(int ProductID, bool Active, bool UpdReplCosN, 
            bool UCostCli,decimal BaseCost, DateTime CostCtrlDate, int CostCtrlDays, bool UpdBaseCost)
        {
            string retval = "white";
            if (ProductID != 0)
            {
                DateTime Hoy = DateTime.Today;
                if (!Active)
                    retval = "darkslategray";
                else
                {
                    if (UpdReplCosN)
                    {
                        retval = "brown";
                    }
                    else
                    {
                        if (UCostCli)
                        {
                            if (BaseCost <= 0) retval = "red";
                            else
                            {
                                if (CostCtrlDate.AddDays(CostCtrlDays) >= Hoy)
                                {
                                    if (UpdBaseCost)
                                        retval = "greenyellow";
                                    else retval = "violeta";
                                }
                                else
                                {
                                    if (CostCtrlDate.AddDays(CostCtrlDays + CostCtrlDays) <= Hoy)
                                    {
                                        if (UpdBaseCost)
                                            retval = "red";
                                        else retval = "blue";
                                    }
                                    else
                                    {
                                        if (UpdBaseCost)
                                            retval = "yellow";
                                        else retval = "gray";
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return retval;
        }
        #endregion

        #region GetBaseCostColor
        public static string GetBaseCostColorLetter(int ProductID, bool Active, bool UpdReplCosN,
            bool UCostCli, decimal BaseCost, DateTime CostCtrlDate, int CostCtrlDays, bool UpdBaseCost)
        {
            string retval = "N";
            if (ProductID != 0)
            {
                DateTime Hoy = DateTime.Today;
                if (!Active)
                    retval = "N";
                else
                {
                    if (UpdReplCosN)
                    {
                        retval = "N";
                    }
                    else
                    {
                        if (UCostCli)
                        {
                            if (BaseCost <= 0) retval = "R";
                            else
                            {
                                if (CostCtrlDate.AddDays(CostCtrlDays) >= Hoy)
                                {
                                    if (UpdBaseCost)
                                        retval = "V";
                                    else retval = "L";
                                }
                                else
                                {
                                    if (CostCtrlDate.AddDays(CostCtrlDays + CostCtrlDays) <= Hoy)
                                    {
                                        if (UpdBaseCost)
                                            retval = "R";
                                        else retval = "Z";
                                    }
                                    else
                                    {
                                        if (UpdBaseCost)
                                            retval = "A";
                                        else retval = "O";
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return retval;
        }
        #endregion

        #region GetUnidPriceByUnitPrice
        public static decimal GetUnidPriceByUnitPrice(decimal UnitPrice, int Units, int DecPrice)
        {
            decimal RetVal = Units == 0 ? UnitPrice : Math.Round(UnitPrice / Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetUnitPriceByUnidPrice
        public static decimal GetUnitPriceByUnidPrice(decimal UnidPrice, int Units, int DecPrice)
        {
            decimal RetVal = Math.Round(UnidPrice * Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetPriceByDiscs
        public static decimal GetPriceByDiscs(decimal UnitPrice, decimal Disc1, decimal Disc2, int DecPrice)
        {
            decimal RetVal = UnitPrice - Math.Round(UnitPrice * Disc1 / 100, DecPrice);
            RetVal = RetVal - Math.Round(RetVal * Disc2 / 100, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetDrogPriceByPUtil
        public static decimal GetDrogPriceByPUtil(decimal UnitPCost, decimal PUtil, int DecPrice)
        {
            decimal RetVal = UnitPCost + Math.Round(UnitPCost * PUtil / 100, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetPriceUnidByPrice
        public static decimal GetPriceUnidByPrice(decimal Price, int Units, int DecPrice)
        {
            decimal RetVal = Units == 0 ? Price : Math.Round(Price / Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetPriceByPriceUnid
        public static decimal GetPriceByPriceUnid(decimal PriceUnid, int Units, int DecPrice)
        {
            decimal RetVal = Math.Round(PriceUnid * Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetDiscByPrice
        public static decimal GetDiscByPrice(decimal UnitPrice, decimal Price, int DecPrice)
        {
            decimal RetVal = UnitPrice > 0 ? ((100 * Price / UnitPrice) - 100) * -1 : 0;
            return RetVal;
        }
        #endregion

        #region GetPUtilByPrice
        public static decimal GetPUtilByPrice(decimal UnitPCost, decimal Price, int DecPrice)
        {
            decimal RetVal = UnitPCost > 0 ? (100 * Price / UnitPCost) - 100 : 0;
            return RetVal;
        }
        #endregion

        #region GetUnidPCostByUnitPCost
        public static decimal GetUnidPCostByUnitPCost(decimal UnitPCost, int Units, int DecPrice)
        {
            decimal RetVal = Units == 0 ? UnitPCost : Math.Round(UnitPCost / Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetUnitPCostByUnidPCost
        public static decimal GetUnitPCostByUnidPCost(decimal UnidPCost, int Units, int DecPrice)
        {
            decimal RetVal = Math.Round(UnidPCost * Units, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetPDiscByUnitPCost
        public static decimal GetPDiscByUnitPCost(decimal UnitPrice, decimal UnitPCost, int DecPrice)
        {
            decimal RetVal = UnitPrice > 0 ? ((100 * UnitPCost / UnitPrice) - 100) * -1 : 0;
            return RetVal;
        }
        #endregion

        #region GetUnitPCostByPDiscs
        public static decimal GetUnitPCostByPDiscs(decimal UnitPrice, decimal PDisc1, decimal PDisc2, int DecPrice)
        {
            decimal RetVal = UnitPrice - Math.Round(UnitPrice * PDisc1 / 100, DecPrice);
            RetVal = RetVal - Math.Round(RetVal * PDisc2 / 100, DecPrice);
            return RetVal;
        }
        #endregion
    }
}
