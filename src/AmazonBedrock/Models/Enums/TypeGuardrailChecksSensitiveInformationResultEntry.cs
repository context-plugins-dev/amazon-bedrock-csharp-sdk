using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The PII entity type that was detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailChecksSensitiveInformationResultEntry>))]
public sealed class TypeGuardrailChecksSensitiveInformationResultEntry : OpenStringEnum<TypeGuardrailChecksSensitiveInformationResultEntry>
{
    private TypeGuardrailChecksSensitiveInformationResultEntry(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Address = new("ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Age = new("AGE");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry AwsAccessKey = new("AWS_ACCESS_KEY");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry AwsSecretKey = new("AWS_SECRET_KEY");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry CaHealthNumber = new("CA_HEALTH_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry CaSocialInsuranceNumber = new(
        "CA_SOCIAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry CreditDebitCardCvv = new(
        "CREDIT_DEBIT_CARD_CVV");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry CreditDebitCardExpiry = new(
        "CREDIT_DEBIT_CARD_EXPIRY");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry CreditDebitCardNumber = new(
        "CREDIT_DEBIT_CARD_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry DriverId = new("DRIVER_ID");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Email = new("EMAIL");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry InternationalBankAccountNumber = new(
        "INTERNATIONAL_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry IpAddress = new("IP_ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry LicensePlate = new("LICENSE_PLATE");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry MacAddress = new("MAC_ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Name = new("NAME");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Password = new("PASSWORD");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Phone = new("PHONE");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Pin = new("PIN");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry SwiftCode = new("SWIFT_CODE");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UkNationalHealthServiceNumber = new(
        "UK_NATIONAL_HEALTH_SERVICE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UkNationalInsuranceNumber = new(
        "UK_NATIONAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UkUniqueTaxpayerReferenceNumber = new(
        "UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Url = new("URL");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry Username = new("USERNAME");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UsBankAccountNumber = new(
        "US_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UsBankRoutingNumber = new(
        "US_BANK_ROUTING_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UsIndividualTaxIdentificationNumber = new(
        "US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UsPassportNumber = new(
        "US_PASSPORT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry UsSocialSecurityNumber = new(
        "US_SOCIAL_SECURITY_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationResultEntry VehicleIdentificationNumber = new(
        "VEHICLE_IDENTIFICATION_NUMBER");

    public TResult Match<TResult>(Func<TResult> onAddress,
        Func<TResult> onAge,
        Func<TResult> onAwsAccessKey,
        Func<TResult> onAwsSecretKey,
        Func<TResult> onCaHealthNumber,
        Func<TResult> onCaSocialInsuranceNumber,
        Func<TResult> onCreditDebitCardCvv,
        Func<TResult> onCreditDebitCardExpiry,
        Func<TResult> onCreditDebitCardNumber,
        Func<TResult> onDriverId,
        Func<TResult> onEmail,
        Func<TResult> onInternationalBankAccountNumber,
        Func<TResult> onIpAddress,
        Func<TResult> onLicensePlate,
        Func<TResult> onMacAddress,
        Func<TResult> onName,
        Func<TResult> onPassword,
        Func<TResult> onPhone,
        Func<TResult> onPin,
        Func<TResult> onSwiftCode,
        Func<TResult> onUkNationalHealthServiceNumber,
        Func<TResult> onUkNationalInsuranceNumber,
        Func<TResult> onUkUniqueTaxpayerReferenceNumber,
        Func<TResult> onUrl,
        Func<TResult> onUsername,
        Func<TResult> onUsBankAccountNumber,
        Func<TResult> onUsBankRoutingNumber,
        Func<TResult> onUsIndividualTaxIdentificationNumber,
        Func<TResult> onUsPassportNumber,
        Func<TResult> onUsSocialSecurityNumber,
        Func<TResult> onVehicleIdentificationNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Address => onAddress(),
            _ when this == Age => onAge(),
            _ when this == AwsAccessKey => onAwsAccessKey(),
            _ when this == AwsSecretKey => onAwsSecretKey(),
            _ when this == CaHealthNumber => onCaHealthNumber(),
            _ when this == CaSocialInsuranceNumber => onCaSocialInsuranceNumber(),
            _ when this == CreditDebitCardCvv => onCreditDebitCardCvv(),
            _ when this == CreditDebitCardExpiry => onCreditDebitCardExpiry(),
            _ when this == CreditDebitCardNumber => onCreditDebitCardNumber(),
            _ when this == DriverId => onDriverId(),
            _ when this == Email => onEmail(),
            _ when this == InternationalBankAccountNumber => onInternationalBankAccountNumber(),
            _ when this == IpAddress => onIpAddress(),
            _ when this == LicensePlate => onLicensePlate(),
            _ when this == MacAddress => onMacAddress(),
            _ when this == Name => onName(),
            _ when this == Password => onPassword(),
            _ when this == Phone => onPhone(),
            _ when this == Pin => onPin(),
            _ when this == SwiftCode => onSwiftCode(),
            _ when this == UkNationalHealthServiceNumber => onUkNationalHealthServiceNumber(),
            _ when this == UkNationalInsuranceNumber => onUkNationalInsuranceNumber(),
            _ when this == UkUniqueTaxpayerReferenceNumber => onUkUniqueTaxpayerReferenceNumber(),
            _ when this == Url => onUrl(),
            _ when this == Username => onUsername(),
            _ when this == UsBankAccountNumber => onUsBankAccountNumber(),
            _ when this == UsBankRoutingNumber => onUsBankRoutingNumber(),
            _ when this == UsIndividualTaxIdentificationNumber => onUsIndividualTaxIdentificationNumber(),
            _ when this == UsPassportNumber => onUsPassportNumber(),
            _ when this == UsSocialSecurityNumber => onUsSocialSecurityNumber(),
            _ when this == VehicleIdentificationNumber => onVehicleIdentificationNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onAddress,
        Action onAge,
        Action onAwsAccessKey,
        Action onAwsSecretKey,
        Action onCaHealthNumber,
        Action onCaSocialInsuranceNumber,
        Action onCreditDebitCardCvv,
        Action onCreditDebitCardExpiry,
        Action onCreditDebitCardNumber,
        Action onDriverId,
        Action onEmail,
        Action onInternationalBankAccountNumber,
        Action onIpAddress,
        Action onLicensePlate,
        Action onMacAddress,
        Action onName,
        Action onPassword,
        Action onPhone,
        Action onPin,
        Action onSwiftCode,
        Action onUkNationalHealthServiceNumber,
        Action onUkNationalInsuranceNumber,
        Action onUkUniqueTaxpayerReferenceNumber,
        Action onUrl,
        Action onUsername,
        Action onUsBankAccountNumber,
        Action onUsBankRoutingNumber,
        Action onUsIndividualTaxIdentificationNumber,
        Action onUsPassportNumber,
        Action onUsSocialSecurityNumber,
        Action onVehicleIdentificationNumber,
        Action<string> otherwise)
    {
        if (this == Address) onAddress();
        else if (this == Age) onAge();
        else if (this == AwsAccessKey) onAwsAccessKey();
        else if (this == AwsSecretKey) onAwsSecretKey();
        else if (this == CaHealthNumber) onCaHealthNumber();
        else if (this == CaSocialInsuranceNumber) onCaSocialInsuranceNumber();
        else if (this == CreditDebitCardCvv) onCreditDebitCardCvv();
        else if (this == CreditDebitCardExpiry) onCreditDebitCardExpiry();
        else if (this == CreditDebitCardNumber) onCreditDebitCardNumber();
        else if (this == DriverId) onDriverId();
        else if (this == Email) onEmail();
        else if (this == InternationalBankAccountNumber) onInternationalBankAccountNumber();
        else if (this == IpAddress) onIpAddress();
        else if (this == LicensePlate) onLicensePlate();
        else if (this == MacAddress) onMacAddress();
        else if (this == Name) onName();
        else if (this == Password) onPassword();
        else if (this == Phone) onPhone();
        else if (this == Pin) onPin();
        else if (this == SwiftCode) onSwiftCode();
        else if (this == UkNationalHealthServiceNumber) onUkNationalHealthServiceNumber();
        else if (this == UkNationalInsuranceNumber) onUkNationalInsuranceNumber();
        else if (this == UkUniqueTaxpayerReferenceNumber) onUkUniqueTaxpayerReferenceNumber();
        else if (this == Url) onUrl();
        else if (this == Username) onUsername();
        else if (this == UsBankAccountNumber) onUsBankAccountNumber();
        else if (this == UsBankRoutingNumber) onUsBankRoutingNumber();
        else if (this == UsIndividualTaxIdentificationNumber) onUsIndividualTaxIdentificationNumber();
        else if (this == UsPassportNumber) onUsPassportNumber();
        else if (this == UsSocialSecurityNumber) onUsSocialSecurityNumber();
        else if (this == VehicleIdentificationNumber) onVehicleIdentificationNumber();
        else otherwise(Value);
    }
}
