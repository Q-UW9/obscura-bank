using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Obscura.Api.Accounts;

namespace Obscura.Api.Transfers;

// JSON body of POST /api/transfers (E4)
// Nullable - a client can leave fields out
// Amount is a string of integer piconero, like every amount in the API
public sealed record TransferRequest(string? Recipient, string? Amount);

// A request that passed validation: canonical account number, amount in range
public sealed record ValidTransfer(string RecipientNumber, long Amount);

public static class TransferValidator
{
    // true  -> transfer is set, errors is empty
    // false -> errors holds field name -> message (400 ProblemDetails)
    // Nothing here touches the database: malformed input never costs a lookup
    public static bool TryValidate(
        TransferRequest request,
        long maxAmount,
        [NotNullWhen(true)] out ValidTransfer? transfer,
        out Dictionary<string, string[]> errors)
    {
        transfer = null;
        errors = [];

        if (!AccountNumber.TryNormalize(request.Recipient, out var recipient))
            errors["recipient"] = ["Enter a valid account number."];

        // Digits only: no sign, no decimal point, no spaces, no exponent
        // NumberStyles.None allows nothing but digits; outside long -> false
        if (!long.TryParse(request.Amount, NumberStyles.None, CultureInfo.InvariantCulture, out var amount)
            || amount < 1
            || amount > maxAmount)
            errors["amount"] = [$"Enter an amount from 1 to {maxAmount} piconero."];

        if (errors.Count > 0)
            return false;

        // recipient is non-null here: TryNormalize returned true (NotNullWhen), and the error branch returned above
        transfer = new ValidTransfer(recipient!, amount);
        return true;
    }
}