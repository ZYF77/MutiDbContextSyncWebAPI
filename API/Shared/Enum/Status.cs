namespace API.Shared.Enum;

public enum BasicStatus
{
    Nomal = 0,
    Deleted = 1
}

public enum BillStatus
{
    Created = 0,
    Submitted = 1,
    Audited = 5,
    Processing = 10,
    Completed = 20,
    Closed = 30
}
