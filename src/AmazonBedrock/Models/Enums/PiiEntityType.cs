using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PiiEntityType>))]
public sealed class PiiEntityType : OpenStringEnum<PiiEntityType>
{
    private PiiEntityType(string value) : base(value)
    {
    }

    public static readonly PiiEntityType All = new("ALL");

    public static readonly PiiEntityType Address = new("ADDRESS");

    public static readonly PiiEntityType Age = new("AGE");

    public static readonly PiiEntityType Name = new("NAME");

    public static readonly PiiEntityType Email = new("EMAIL");

    public static readonly PiiEntityType Phone = new("PHONE");

    public static readonly PiiEntityType Username = new("USERNAME");

    public static readonly PiiEntityType Password = new("PASSWORD");

    public static readonly PiiEntityType DriverId = new("DRIVER_ID");

    public static readonly PiiEntityType LicensePlate = new("LICENSE_PLATE");

    public static readonly PiiEntityType VehicleIdentificationNumber = new("VEHICLE_IDENTIFICATION_NUMBER");

    public static readonly PiiEntityType CreditDebitCardCvv = new("CREDIT_DEBIT_CARD_CVV");

    public static readonly PiiEntityType CreditDebitCardExpiry = new("CREDIT_DEBIT_CARD_EXPIRY");

    public static readonly PiiEntityType CreditDebitCardNumber = new("CREDIT_DEBIT_CARD_NUMBER");

    public static readonly PiiEntityType Pin = new("PIN");

    public static readonly PiiEntityType InternationalBankAccountNumber = new("INTERNATIONAL_BANK_ACCOUNT_NUMBER");

    public static readonly PiiEntityType SwiftCode = new("SWIFT_CODE");

    public static readonly PiiEntityType IpAddress = new("IP_ADDRESS");

    public static readonly PiiEntityType MacAddress = new("MAC_ADDRESS");

    public static readonly PiiEntityType Url = new("URL");

    public static readonly PiiEntityType AwsAccessKey = new("AWS_ACCESS_KEY");

    public static readonly PiiEntityType AwsSecretKey = new("AWS_SECRET_KEY");

    public static readonly PiiEntityType UsBankAccountNumber = new("US_BANK_ACCOUNT_NUMBER");

    public static readonly PiiEntityType UsBankRoutingNumber = new("US_BANK_ROUTING_NUMBER");

    public static readonly PiiEntityType UsIndividualTaxIdentificationNumber = new(
        "US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER");

    public static readonly PiiEntityType UsPassportNumber = new("US_PASSPORT_NUMBER");

    public static readonly PiiEntityType UsSocialSecurityNumber = new("US_SOCIAL_SECURITY_NUMBER");

    public static readonly PiiEntityType CaHealthNumber = new("CA_HEALTH_NUMBER");

    public static readonly PiiEntityType CaSocialInsuranceNumber = new("CA_SOCIAL_INSURANCE_NUMBER");

    public static readonly PiiEntityType UkNationalHealthServiceNumber = new("UK_NATIONAL_HEALTH_SERVICE_NUMBER");

    public static readonly PiiEntityType UkNationalInsuranceNumber = new("UK_NATIONAL_INSURANCE_NUMBER");

    public static readonly PiiEntityType UkUniqueTaxpayerReferenceNumber = new("UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAddress,
        Func<TResult> onAge,
        Func<TResult> onName,
        Func<TResult> onEmail,
        Func<TResult> onPhone,
        Func<TResult> onUsername,
        Func<TResult> onPassword,
        Func<TResult> onDriverId,
        Func<TResult> onLicensePlate,
        Func<TResult> onVehicleIdentificationNumber,
        Func<TResult> onCreditDebitCardCvv,
        Func<TResult> onCreditDebitCardExpiry,
        Func<TResult> onCreditDebitCardNumber,
        Func<TResult> onPin,
        Func<TResult> onInternationalBankAccountNumber,
        Func<TResult> onSwiftCode,
        Func<TResult> onIpAddress,
        Func<TResult> onMacAddress,
        Func<TResult> onUrl,
        Func<TResult> onAwsAccessKey,
        Func<TResult> onAwsSecretKey,
        Func<TResult> onUsBankAccountNumber,
        Func<TResult> onUsBankRoutingNumber,
        Func<TResult> onUsIndividualTaxIdentificationNumber,
        Func<TResult> onUsPassportNumber,
        Func<TResult> onUsSocialSecurityNumber,
        Func<TResult> onCaHealthNumber,
        Func<TResult> onCaSocialInsuranceNumber,
        Func<TResult> onUkNationalHealthServiceNumber,
        Func<TResult> onUkNationalInsuranceNumber,
        Func<TResult> onUkUniqueTaxpayerReferenceNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Address => onAddress(),
            _ when this == Age => onAge(),
            _ when this == Name => onName(),
            _ when this == Email => onEmail(),
            _ when this == Phone => onPhone(),
            _ when this == Username => onUsername(),
            _ when this == Password => onPassword(),
            _ when this == DriverId => onDriverId(),
            _ when this == LicensePlate => onLicensePlate(),
            _ when this == VehicleIdentificationNumber => onVehicleIdentificationNumber(),
            _ when this == CreditDebitCardCvv => onCreditDebitCardCvv(),
            _ when this == CreditDebitCardExpiry => onCreditDebitCardExpiry(),
            _ when this == CreditDebitCardNumber => onCreditDebitCardNumber(),
            _ when this == Pin => onPin(),
            _ when this == InternationalBankAccountNumber => onInternationalBankAccountNumber(),
            _ when this == SwiftCode => onSwiftCode(),
            _ when this == IpAddress => onIpAddress(),
            _ when this == MacAddress => onMacAddress(),
            _ when this == Url => onUrl(),
            _ when this == AwsAccessKey => onAwsAccessKey(),
            _ when this == AwsSecretKey => onAwsSecretKey(),
            _ when this == UsBankAccountNumber => onUsBankAccountNumber(),
            _ when this == UsBankRoutingNumber => onUsBankRoutingNumber(),
            _ when this == UsIndividualTaxIdentificationNumber => onUsIndividualTaxIdentificationNumber(),
            _ when this == UsPassportNumber => onUsPassportNumber(),
            _ when this == UsSocialSecurityNumber => onUsSocialSecurityNumber(),
            _ when this == CaHealthNumber => onCaHealthNumber(),
            _ when this == CaSocialInsuranceNumber => onCaSocialInsuranceNumber(),
            _ when this == UkNationalHealthServiceNumber => onUkNationalHealthServiceNumber(),
            _ when this == UkNationalInsuranceNumber => onUkNationalInsuranceNumber(),
            _ when this == UkUniqueTaxpayerReferenceNumber => onUkUniqueTaxpayerReferenceNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onAddress,
        Action onAge,
        Action onName,
        Action onEmail,
        Action onPhone,
        Action onUsername,
        Action onPassword,
        Action onDriverId,
        Action onLicensePlate,
        Action onVehicleIdentificationNumber,
        Action onCreditDebitCardCvv,
        Action onCreditDebitCardExpiry,
        Action onCreditDebitCardNumber,
        Action onPin,
        Action onInternationalBankAccountNumber,
        Action onSwiftCode,
        Action onIpAddress,
        Action onMacAddress,
        Action onUrl,
        Action onAwsAccessKey,
        Action onAwsSecretKey,
        Action onUsBankAccountNumber,
        Action onUsBankRoutingNumber,
        Action onUsIndividualTaxIdentificationNumber,
        Action onUsPassportNumber,
        Action onUsSocialSecurityNumber,
        Action onCaHealthNumber,
        Action onCaSocialInsuranceNumber,
        Action onUkNationalHealthServiceNumber,
        Action onUkNationalInsuranceNumber,
        Action onUkUniqueTaxpayerReferenceNumber,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Address) onAddress();
        else if (this == Age) onAge();
        else if (this == Name) onName();
        else if (this == Email) onEmail();
        else if (this == Phone) onPhone();
        else if (this == Username) onUsername();
        else if (this == Password) onPassword();
        else if (this == DriverId) onDriverId();
        else if (this == LicensePlate) onLicensePlate();
        else if (this == VehicleIdentificationNumber) onVehicleIdentificationNumber();
        else if (this == CreditDebitCardCvv) onCreditDebitCardCvv();
        else if (this == CreditDebitCardExpiry) onCreditDebitCardExpiry();
        else if (this == CreditDebitCardNumber) onCreditDebitCardNumber();
        else if (this == Pin) onPin();
        else if (this == InternationalBankAccountNumber) onInternationalBankAccountNumber();
        else if (this == SwiftCode) onSwiftCode();
        else if (this == IpAddress) onIpAddress();
        else if (this == MacAddress) onMacAddress();
        else if (this == Url) onUrl();
        else if (this == AwsAccessKey) onAwsAccessKey();
        else if (this == AwsSecretKey) onAwsSecretKey();
        else if (this == UsBankAccountNumber) onUsBankAccountNumber();
        else if (this == UsBankRoutingNumber) onUsBankRoutingNumber();
        else if (this == UsIndividualTaxIdentificationNumber) onUsIndividualTaxIdentificationNumber();
        else if (this == UsPassportNumber) onUsPassportNumber();
        else if (this == UsSocialSecurityNumber) onUsSocialSecurityNumber();
        else if (this == CaHealthNumber) onCaHealthNumber();
        else if (this == CaSocialInsuranceNumber) onCaSocialInsuranceNumber();
        else if (this == UkNationalHealthServiceNumber) onUkNationalHealthServiceNumber();
        else if (this == UkNationalInsuranceNumber) onUkNationalInsuranceNumber();
        else if (this == UkUniqueTaxpayerReferenceNumber) onUkUniqueTaxpayerReferenceNumber();
        else otherwise(Value);
    }
}
