#region CompletedShipment

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode)
        : base(trackingCode)
    {
    }
}

#endregion