/* Empiria Operations ****************************************************************************************
*                                                                                                            *
*  Module   : Orders Management                          Component : Domain Layer                            *
*  Assembly : Empiria.Orders.Core.dll                    Pattern   : Information Holder                      *
*  Type     : Order                                      License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents an abstract order.                                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Linq;

using Empiria.Financial;
using Empiria.Json;
using Empiria.Locations;
using Empiria.Ontology;
using Empiria.Parties;
using Empiria.StateEnums;
using Empiria.Time;

using Empiria.Budgeting;

using Empiria.Orders.Data;

namespace Empiria.Orders {

  /// <summary>Represents an abstract order.</summary>
  [PartitionedType(typeof(OrderType))]
  abstract public class Order : BaseObject, IBudgetable {

    #region Fields

    static internal readonly string PENDING_ORDER_NO = "Por asignar";

    private readonly OrderItems _items;
    private readonly OrderTaxes _taxes;

    #endregion Fields

    #region Constructors and parsers

    public Order() {
      //no-op
    }


    protected Order(OrderType orderType) : base(orderType) {
      // Required by Empiria Framework for all partitioned types.

      OrderNo = PENDING_ORDER_NO;

      _items = new OrderItems(this);
      _taxes = new OrderTaxes(this);
    }

    protected Order(Requisition requisition, OrderType orderType) : this(orderType) {
      Assertion.Require(requisition, nameof(requisition));
      Assertion.Require(!requisition.IsEmptyInstance, nameof(requisition));

      Requisition = requisition;
      Currency = requisition.Currency;
      ExchangeRate = requisition.ExchangeRate;
    }

    static public Order Parse(int id) => ParseId<Order>(id);

    static public Order Parse(string uid) => ParseKey<Order>(uid);

    static public Order Empty => ParseEmpty<Order>();

    static public FixedList<T> GetList<T>() where T : Order {
      return BaseObject.GetFullList<T>("ORDER_STATUS <> 'X'", "ORDER_NO")
                       .ToFixedList();
    }

    #endregion Constructors and parsers

    #region Properties

    public OrderType OrderType {
      get {
        return (OrderType) GetEmpiriaType();
      }
    }


    [DataField("ORDER_CATEGORY_ID")]
    public OrderCategory Category {
      get; protected set;
    }


    [DataField("ORDER_REQUISITION_ID")]
    private int _requisitionId = -1;

    public Requisition Requisition {
      get {
        if (this.IsEmptyInstance || this is Requisition) {
          return Requisition.Empty;
        }

        return Requisition.Parse(_requisitionId);
      }
      private set {
        if (this is Requisition) {
          _requisitionId = -1;
        } else {
          _requisitionId = value.Id;
        }
      }
    }


    [DataField("ORDER_CONTRACT_ID")]
    private int _contractId = -1;
    public Order Contract {
      get {
        if (this.IsEmptyInstance) {
          return this;
        }
        return Order.Parse(_contractId);
      }
      protected set {
        _contractId = value.Id;
      }
    }


    [DataField("ORDER_PARENT_ID")]
    private int _parentId = -1;

    public Order ParentOrder {
      get {
        if (this.IsEmptyInstance) {
          return this;
        }
        return Parse(_parentId);
      }
      protected set {
        _parentId = value.Id;
      }
    }


    [DataField("ORDER_NO")]
    public string OrderNo {
      get; protected set;
    }


    [DataField("ORDER_NAME")]
    public string Name {
      get; private set;
    }


    [DataField("ORDER_DESCRIPTION")]
    public string Description {
      get; private set;
    }

    string INamedEntity.Name {
      get {
        return Name;
      }
    }

    [DataField("ORDER_OBSERVATIONS")]
    public string Observations {
      get; private set;
    }


    [DataField("ORDER_JUSTIFICATION")]
    public string Justification {
      get; private set;
    }


    [DataField("ORDER_IDENTIFICATORS")]
    private string _identificators = string.Empty;

    public FixedList<string> Identificators {
      get {
        return _identificators.Split(' ').ToFixedList();
      }
    }


    [DataField("ORDER_TAGS")]
    private string _tags = string.Empty;

    public FixedList<string> Tags {
      get {
        return _tags.Split(' ').ToFixedList();
      }
    }


    [DataField("ORDER_START_DATE")]
    public DateTime StartDate {
      get; private set;
    }


    [DataField("ORDER_END_DATE")]
    public DateTime EndDate {
      get; private set;
    }


    [DataField("ORDER_REQUESTED_BY_ID")]
    public Party RequestedBy {
      get; private set;
    }


    [DataField("ORDER_REQUESTED_TIME")]
    public DateTime RequestedTime {
      get; internal set;
    }


    [DataField("ORDER_REQUIRED_TIME")]
    public DateTime RequiredTime {
      get; private set;
    }


    [DataField("ORDER_RESPONSIBLE_ID")]
    public Party Responsible {
      get; private set;
    }


    [DataField("ORDER_BENEFICARY_ID")]
    public Party Beneficiary {
      get; private set;
    }

    [DataField("ORDER_PROVIDER_ID")]
    public Party Provider {
      get; private set;
    }


    [DataField("ORDER_WAREHOUSE_ID")]
    public Location Warehouse {
      get; protected set;
    }


    [DataField("ORDER_DELIVERY_PLACE_ID")]
    public Location DeliveryPlace {
      get; protected set;
    }

    [DataField("ORDER_PROJECT_ID")]
    public FinancialCostObject CostObject {
      get; private set;
    }


    [DataField("ORDER_GEO_ORIGIN_ID")]
    public Location Origin {
      get; private set;
    }


    [DataField("ORDER_CURRENCY_ID")]
    public Currency Currency {
      get; private set;
    }


    public decimal ExchangeRate {
      get {
        return ExtData.Get("exchangeRate", 1m);
      }
      private set {
        ExtData.SetIf("exchangeRate", value, value != 1m);
      }
    }


    [DataField("ORDER_BUDGET_TYPE_ID")]
    public BudgetType BudgetType {
      get; private set;
    }


    [DataField("ORDER_BASE_BUDGET_ID")]
    public Budget BaseBudget {
      get; private set;
    }

    public FixedList<Budget> Budgets {
      get {
        return ExtData.GetFixedList<Budget>("budgets", false);
      }
      private set {
        ExtData.SetIf("budgets", value.Select(x => (object) x.Id).ToList(), value.Count != 0);
      }
    }


    public string BudgetPeriodName {
      get {
        if (Budgets.Count == 0) {
          return "No aplica";
        }

        if (Budgets.Count == 1) {
          return Budgets[0].Name;
        }

        var periodName = $"{Budgets.First().Year} - {Budgets.Last().Year}";

        return $"{BudgetType.DisplayName} {periodName}";
      }
    }


    public bool HasBudgetableItems {
      get {
        return Items.GetItems().Any(x => x.IsBudgetable);
      }
    }


    public bool IsMultiYear {
      get {
        return Budgets.Count > 1;
      }
    }


    [DataField("ORDER_SOURCE_ID")]
    public OperationSource Source {
      get; private set;
    }


    [DataField("ORDER_PRIORITY", Default = Priority.Normal)]
    public Priority Priority {
      get; private set;
    }


    [DataField("ORDER_CONDITIONS_EXT_DATA")]
    protected internal JsonObject ConditionsData {
      get; private set;
    }


    [DataField("ORDER_SPECIFICATION_EXT_DATA")]
    protected internal JsonObject SpecificationsData {
      get; private set;
    }


    [DataField("ORDER_DELIVERY_EXT_DATA")]
    protected internal JsonObject DeliveryData {
      get; private set;
    }


    [DataField("ORDER_EXT_DATA")]
    protected internal JsonObject ExtData {
      get; private set;
    }


    public virtual string Keywords {
      get {
        return OrderNo.ToLower() + " " +
              (Requisition.IsEmptyInstance ? string.Empty : Requisition.OrderNo.ToLower()) +
              (Contract.IsEmptyInstance ? string.Empty : Contract.OrderNo.ToLower()) + " " +
               EmpiriaString.BuildKeywords(Name, Description, Beneficiary.Keywords,
                                           Provider.Keywords, CostObject.Keywords,
                                           Requisition.IsEmptyInstance ? string.Empty : Requisition.Keywords,
                                           Contract.IsEmptyInstance ? string.Empty : Contract.Keywords,
                                           Responsible.Keywords);
      }
    }


    [DataField("ORDER_AUTHORIZATION_TIME")]
    public DateTime AuthorizationTime {
      get; private set;
    }


    [DataField("ORDER_AUTHORIZED_BY_ID")]
    public Party AuthorizedBy {
      get; private set;
    }


    [DataField("ORDER_CLOSING_TIME")]
    public DateTime ClosingTime {
      get; private set;
    }


    [DataField("ORDER_CLOSED_BY_ID")]
    public Party ClosedBy {
      get; private set;
    }


    [DataField("ORDER_POSTING_TIME")]
    public DateTime PostingTime {
      get; private set;
    }


    [DataField("ORDER_POSTED_BY_ID")]
    public Party PostedBy {
      get; private set;
    }


    [DataField("ORDER_STATUS", Default = EntityStatus.Pending)]
    public EntityStatus Status {
      get; private set;
    }


    public string GuaranteeNotes {
      get {
        return ConditionsData.Get("guarantees", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("guarantees", value);
      }
    }


    public string PenaltyNotes {
      get {
        return ConditionsData.Get("penalties", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("penalties", value);
      }
    }


    public string PaymentConditions {
      get {
        return ConditionsData.Get("paymentConditions", string.Empty);
      }
      set {
        ConditionsData.SetIfValue("paymentConditions", value);
      }
    }


    public string DeliveryNotes {
      get {
        return DeliveryData.Get("notes", string.Empty);
      }
      private set {
        DeliveryData.SetIfValue("notes", value);
      }
    }


    public int EstimatedMonths {
      get {
        return ExtData.Get("estimatedMonths", GetMonthsDuration());
      }
      private set {
        ExtData.SetIf("estimatedMonths", value, value != GetMonthsDuration());
      }
    }


    public bool IsForMultipleBeneficiaries {
      get {
        return ExtData.Get("multipleBeneficiaries", false);
      }
      private set {
        ExtData.SetIf("multipleBeneficiaries", value, value);
      }
    }


    public OrderItems Items {
      get {
        return _items;
      }
    }


    public decimal Subtotal {
      get {
        return Items.Subtotal;
      }
    }


    public OrderTaxes Taxes {
      get {
        return _taxes;
      }
    }


    public decimal Total {
      get {
        return Subtotal + Taxes.Total;
      }
    }


    public OrderRules Rules {
      get {
        return new OrderRules(this);
      }
    }


    public bool HasOnlyPastYearBudgets {
      get {
        if (BudgetType == BudgetType.None) {
          return false;
        }

        var budgets = Budgets.FindAll(x => x.IsBudgetable);

        if (budgets.Count == 0) {
          return BaseBudget.IsPastYear;
        }

        return budgets.All(x => x.IsPastYear);
      }
    }


    public bool HasPastYearItems {
      get {
        return Items.GetItems()
                    .Any(x => x.Budget.IsPastYear);
      }
    }


    #endregion Properties

    #region IBudgetable interface implementation

    BudgetableData IBudgetable.Data {
      get {
        return OrderBudgetMapper.Map(this);
      }
    }


    FixedList<BudgetableItemData> IBudgetable.Items {
      get {
        return _items.GetItems().FindAll(x => x.IsBudgetable)
                                .Select(x => OrderBudgetMapper.Map(x))
                                .ToFixedList();
      }
    }


    FixedList<ITaxEntry> IBudgetable.Taxes {
      get {
        return _taxes.GetList().Cast<ITaxEntry>()
                               .ToFixedList();
      }
    }

    public abstract FixedList<IPayableEntity> GetPayableEntities();

    #endregion IBudgetable interface implementation

    #region Methods

    public virtual void Activate() {
      if (Status == EntityStatus.Active) {
        return;
      }

      Assertion.Require(Status == EntityStatus.Pending ||
                        Status == EntityStatus.Suspended,
                        $"No se puede activar una orden que no está pendiente o suspendida.");

      Assertion.Require(!HasOnlyPastYearBudgets,
                        "No se puede activar una orden que corresponde " +
                        "a ejercicios presupuestales anteriores.");

      RequestedTime = DateTime.Now;
      Status = EntityStatus.Active;

      if (OrderNo == PENDING_ORDER_NO) {
        OrderNo = OrdersData.GenerateOrderNo(this);
      }
    }


    internal protected virtual void Authorization() {

      Assertion.Require(Status == EntityStatus.Pending,
                        $"No se puede autorizar una orden que está en estado {Status.GetName()}: {Id}.");

      Assertion.Require(!HasOnlyPastYearBudgets,
                        "No se puede autorizar una orden que corresponde " +
                        "a ejercicios presupuestales anteriores.");

      Status = EntityStatus.Active;
      AuthorizationTime = DateTime.Now;
      AuthorizedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);
    }


    protected void ClonePropertiesFrom(Order order) {
      BaseBudget = order.BaseBudget;
      Beneficiary = order.Beneficiary;
      Budgets = order.Budgets;
      BudgetType = order.BudgetType;
      Category = order.Category;
      Contract = order.Contract;
      CostObject = order.CostObject;
      Currency = order.Currency;
      Description = order.Description;
      Name = order.Name;
      DeliveryPlace = order.DeliveryPlace;
      EstimatedMonths = order.EstimatedMonths;
      ExchangeRate = order.ExchangeRate;
      _identificators = order._identificators;
      IsForMultipleBeneficiaries = order.IsForMultipleBeneficiaries;
      Justification = order.Justification;
      Observations = order.Observations;
      Origin = order.Origin;
      Priority = order.Priority;
      Provider = order.Provider;
      RequestedBy = order.RequestedBy;
      Requisition = order.Requisition;
      Responsible = order.Responsible;
      Source = order.Source;
      StartDate = order.StartDate;
      EndDate = order.EndDate;
      _tags = order._tags;
      Warehouse = order.Warehouse;
    }


    public virtual void Close(Party closedBy) {
      Assertion.Require(closedBy, nameof(closedBy));

      Assertion.Require(Status == EntityStatus.Active,
                  $"No se puede cerrar una orden que está en estado {Status.GetName()}: {Id}.");

      Status = EntityStatus.Closed;
      ClosedBy = closedBy;
      ClosingTime = DateTime.Now;

      foreach (var item in Items.GetItems()) {
        item.Close();
        item.Save();
      }
    }


    public virtual void Delete() {
      Assertion.Require(Rules.CanDelete(), $"No se puede eliminar esta orden.");

      Status = EntityStatus.Deleted;
    }


    public T GetItem<T>(string orderItemUID) where T : OrderItem {
      var item = _items.Get(orderItemUID);

      Assertion.Require(item, $"Order item {orderItemUID} not found.");

      return (T) item;
    }


    public FixedList<T> GetItems<T>() where T : OrderItem {
      return _items.GetItems().Select(x => (T) x)
                              .ToFixedList();
    }


    public decimal GetTotal() {
      return Items.Subtotal + Taxes.Total;
    }


    public bool HasCrossedBeneficiaries() {
      if (!IsForMultipleBeneficiaries) {
        return false;
      }
      if (!Contract.IsEmptyInstance &&
          Items.GetItems().All(x => x.Beneficiary.Equals(Contract.Beneficiary)) &&
          Items.GetItems().All(x => x.Beneficiary.Equals(Requisition.Beneficiary))) {
        return false;
      }

      return Items.GetItems().Any(x => x.Beneficiary.Distinct(Requisition.Beneficiary));
    }


    protected override void OnSave() {
      if (base.IsNew) {
        PostedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);
        PostingTime = DateTime.Now;
      }
      OrdersData.WriteOrder(this);
    }


    public virtual void Open() {

      Assertion.Require(Status == EntityStatus.Active ||
                        Status == EntityStatus.Closed,
                        $"No se puede abrir una orden que está en estado {Status.GetName()}: {Id}.");


      Assertion.Require(!HasOnlyPastYearBudgets && !HasPastYearItems,
                        "No se puede reabrir una orden que contiene " +
                        "información de ejercicios presupuestales anteriores.");

      Status = EntityStatus.Pending;
      ClosedBy = Party.Empty;
      ClosingTime = ExecutionServer.DateMinValue;

      foreach (var item in Items.GetItems()) {
        item.Open();
        item.Save();
      }
    }


    internal protected virtual void Suspend() {
      Assertion.Require(Rules.CanSuspend(), $"No se puede suspender esta orden.");

      Status = EntityStatus.Suspended;
    }


    internal protected virtual void Update(OrderFields fields) {
      Assertion.Require(fields, nameof(fields));

      if (fields.RequisitionUID.Length != 0 &&
          Requisition.UID != fields.RequisitionUID) {
        Assertion.Require(Items.Count == 0,
          $"No se puede cambiar la requisición ya que esta orden tiene {Items.Count} concepto(s).");
      }

      fields.EnsureValid();

      EnsureCanUpdateBudgetingYear(fields);

      Category = Patcher.Patch(fields.CategoryUID, Category);

      if (!OrderType.Equals(OrderType.Requisition)) {
        Requisition = Patcher.Patch(fields.RequisitionUID, Requisition);
      }

      ParentOrder = Patcher.Patch(fields.ParentOrderUID, ParentOrder);
      Contract = Patcher.Patch(fields.ContractUID, Contract);
      Name = Patcher.PatchClean(fields.Name, "Sin nombre asignado");
      Description = EmpiriaString.Clean(fields.Description);
      Justification = EmpiriaString.Clean(fields.Justification);

      _identificators = EmpiriaString.Tagging(fields.Identificators);
      _tags = EmpiriaString.Tagging(fields.Tags);

      StartDate = Patcher.Patch(fields.StartDate, ExecutionServer.DateMaxValue);
      EndDate = Patcher.Patch(fields.EndDate, ExecutionServer.DateMaxValue);

      RequestedBy = Patcher.Patch(fields.RequestedByUID, RequestedBy);
      RequiredTime = Patcher.Patch(fields.RequiredTime, ExecutionServer.DateMaxValue);

      Responsible = Patcher.Patch(fields.ResponsibleUID, RequestedBy);
      Beneficiary = Patcher.Patch(fields.BeneficiaryUID, RequestedBy);
      IsForMultipleBeneficiaries = fields.IsForMultipleBeneficiaries;
      Provider = Patcher.Patch(fields.ProviderUID, Provider);

      Currency = Patcher.Patch(fields.CurrencyUID, Currency.Default);
      ExchangeRate = Patcher.Patch(fields.ExchangeRate, Requisition.ExchangeRate);

      Source = Patcher.Patch(fields.SourceUID, Source);
      DeliveryPlace = Patcher.Patch(fields.DeliveryPlaceUID, DeliveryPlace);
      CostObject = Patcher.Patch(fields.CostObjectUID, CostObject);

      Priority = fields.Priority.HasValue ? fields.Priority.Value : Priority;

      Observations = Patcher.PatchClean(fields.Observations, "N/A");
      GuaranteeNotes = Patcher.PatchClean(fields.GuaranteeNotes, "N/A");
      PenaltyNotes = Patcher.PatchClean(fields.PenaltyNotes, "N/A");
      PaymentConditions = Patcher.PatchClean(fields.PaymentConditions, "N/A");
      DeliveryNotes = Patcher.PatchClean(fields.DeliveryNotes, "N/A");

      EstimatedMonths = Patcher.Patch(fields.EstimatedMonths, GetMonthsDuration());

      UpdateBudgetData(fields);
    }

    #endregion Methods

    #region Helpers

    protected void EnsureCanUpdateBudgetingYear(OrderFields fields) {

      Assertion.Require(!HasOnlyPastYearBudgets && !HasPastYearItems,
                        "No se puede modificar una orden que contiene " +
                        "información de ejercicios presupuestales anteriores.");

      var budgets = fields.Budgets.Select(x => Budget.Parse(x));

      Assertion.Require(!budgets.Any(x => x.IsPastYear),
                        "No se pueden asignar a una orden presupuestos " +
                        "de ejercicios presupuestales anteriores.");
    }


    private int GetMonthsDuration() {
      return YearMonth.GetMonths(StartDate, EndDate);
    }


    private void UpdateBudgetData(OrderFields fields) {
      FixedList<Budget> budgets = fields.Budgets.Select(x => Budget.Parse(x))
                                                .ToFixedList()
                                                .Sort((x, y) => x.Year.CompareTo(y.Year));

      if (budgets.Count != 0) {
        BaseBudget = budgets.First();

        BudgetType = BaseBudget.BudgetType;

        Budgets = budgets;

      } else if (!BaseBudget.IsEmptyInstance) {

        Budgets = new FixedList<Budget>(new Budget[] { BaseBudget });

        BudgetType = Budgets[0].BudgetType;

      }
    }

    #endregion Helpers

  }  // class Order

}  // namespace Empiria.Orders
