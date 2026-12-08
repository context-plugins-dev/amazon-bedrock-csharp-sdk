using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The PII entity type to detect.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailChecksSensitiveInformationEntityConfig>))]
public sealed class TypeGuardrailChecksSensitiveInformationEntityConfig : OpenStringEnum<TypeGuardrailChecksSensitiveInformationEntityConfig>
{
    private TypeGuardrailChecksSensitiveInformationEntityConfig(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Address = new("ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Age = new("AGE");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig AwsAccessKey = new("AWS_ACCESS_KEY");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig AwsSecretKey = new("AWS_SECRET_KEY");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig CaHealthNumber = new("CA_HEALTH_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig CaSocialInsuranceNumber = new(
        "CA_SOCIAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig CreditDebitCardCvv = new(
        "CREDIT_DEBIT_CARD_CVV");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig CreditDebitCardExpiry = new(
        "CREDIT_DEBIT_CARD_EXPIRY");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig CreditDebitCardNumber = new(
        "CREDIT_DEBIT_CARD_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig DriverId = new("DRIVER_ID");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Email = new("EMAIL");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig InternationalBankAccountNumber = new(
        "INTERNATIONAL_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig IpAddress = new("IP_ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig LicensePlate = new("LICENSE_PLATE");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig MacAddress = new("MAC_ADDRESS");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Name = new("NAME");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Password = new("PASSWORD");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Phone = new("PHONE");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Pin = new("PIN");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig SwiftCode = new("SWIFT_CODE");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UkNationalHealthServiceNumber = new(
        "UK_NATIONAL_HEALTH_SERVICE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UkNationalInsuranceNumber = new(
        "UK_NATIONAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UkUniqueTaxpayerReferenceNumber = new(
        "UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Url = new("URL");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig Username = new("USERNAME");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UsBankAccountNumber = new(
        "US_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UsBankRoutingNumber = new(
        "US_BANK_ROUTING_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UsIndividualTaxIdentificationNumber = new(
        "US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UsPassportNumber = new(
        "US_PASSPORT_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig UsSocialSecurityNumber = new(
        "US_SOCIAL_SECURITY_NUMBER");

    public static readonly TypeGuardrailChecksSensitiveInformationEntityConfig VehicleIdentificationNumber = new(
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
