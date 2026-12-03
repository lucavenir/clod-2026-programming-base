/*
INPUT
orders: [
  ("ORD-1", 100.0),
  ("ORD-2",  50.0),
  ("ORD-3",  80.0),
  ("ORD-4",  30.0)
]
payments: {
  "ORD-1": 100.0,
  "ORD-3":  75.0,
  "ORD-4":  40.0
}

OUTPUT
(
  MissingOrders:    ["ORD-2"],
  AmountMismatches: [("ORD-3", -5.0), ("ORD-4", 10.0)]
)
*/

(List<string> MissingOrders, List<(string Id, double Mismatch)> AmountMismatches)
BankReconciliation(
    List<(string Id, double InvoiceAmount)> orders,
    Dictionary<string, double> payments
)
{
    var missing = orders
        .Where(order => !payments.ContainsKey(order.Id))
        .Select(order => order.Id)
        .ToList();

    var mismatches = orders
        .Select(order =>
        {
            var found = payments.TryGetValue(order.Id, out var paid);
            return (Order: order, Found: found, Paid: paid);
        })
        .Where(x => x.Found && x.Order.InvoiceAmount != x.Paid)
        .Select(x => (x.Order.Id, x.Order.InvoiceAmount - x.Paid))
        .ToList();

    return (
        missing,
        mismatches
    );
}


