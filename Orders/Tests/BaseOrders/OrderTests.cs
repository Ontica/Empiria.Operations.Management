/* Empiria Operations ****************************************************************************************
*                                                                                                            *
*  Module   : Orders Management                          Component : Test cases                              *
*  Assembly : Empiria.Orders.Tests.dll                   Pattern   : Unit Tests                              *
*  Type     : OrderTests                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for Order type.                                                                     *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;
using Empiria.Orders;
using Empiria.StateEnums;
using Xunit;

namespace Empiria.Tests.Orders {

  /// <summary>Unit tests for Order type.</summary>
  public class OrderTests {

    #region Facts

    [Fact]
    public void Should_Read_Empty_Order() {
      var sut = Order.Empty;

      Assert.NotNull(sut);
      Assert.NotNull(sut.Responsible);
      Assert.NotNull(sut.Beneficiary);
      Assert.NotNull(sut.Provider);
    }


    [Fact]
    public void Should_Reject_Activating_A_Past_Year_Order() {
      var sut = Order.GetFullList<Order>()
                     .First(x => x.HasOnlyPastYearBudgets &&
                                 (x.Status == EntityStatus.Pending ||
                                  x.Status == EntityStatus.Suspended));

      var originalStatus = sut.Status;

      var exception = Assert.Throws<AssertionFailsException>(() => sut.Activate());

      Assert.Contains("ejercicios presupuestales anteriores",
                      exception.Message);

      Assert.Equal(originalStatus, sut.Status);
    }


    [Fact]
    public void Should_Reject_Reopening_A_Past_Year_Order() {
      var sut = Order.GetFullList<Order>()
                     .First(x => x.HasOnlyPastYearBudgets &&
                                 (x.Status == EntityStatus.Active ||
                                  x.Status == EntityStatus.Closed));

      var originalStatus = sut.Status;

      var exception = Assert.Throws<AssertionFailsException>(() => sut.Open());

      Assert.Contains("ejercicios presupuestales anteriores",
                      exception.Message);

      Assert.Equal(originalStatus, sut.Status);
    }

    #endregion Facts

  }  // class OrderTests

}  // namespace Empiria.Tests.Orders
