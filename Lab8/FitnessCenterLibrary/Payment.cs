namespace FitnessCenterLibrary;

public record Payment(
    int Id,
    int MemberId,
    decimal Amount,
    DateTime PaidAt
);