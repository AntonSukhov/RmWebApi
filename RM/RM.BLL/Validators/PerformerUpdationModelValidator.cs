using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Validators;
using RM.BLL.Extensions;
using RM.BLL.Validators.Constants;

namespace RM.BLL.Validators;

/// <summary>
/// Проверяет модель обновления исполнителя договоров.
/// </summary>
public class PerformerUpdationModelValidator: AbstractValidator<PerformerUpdationModel>,
                                             IPerformerUpdationModelValidator
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="PerformerUpdationModelValidator"/>.
    /// </summary>
    public PerformerUpdationModelValidator()
    {
        RuleFor(p => p.Id).NotEmpty()
                           .WithMessage(ValidationMessages.NotEmpty)
                           .WithName(FieldNames.PerformerId);

        RuleFor(p => p.Editor).NotEmpty()
                               .WithMessage(ValidationMessages.NotEmpty)
                               .WithName(FieldNames.PerformerEditor);

        RuleFor(p => p.Editor).Length(1, 255)
                               .When(p => !string.IsNullOrWhiteSpace(p.Editor))
                               .WithMessage(ValidationMessages.LengthRange)
                               .WithName(FieldNames.PerformerEditor);

        RuleFor(p => p.Snils).NotEmpty()
                             .WithMessage(ValidationMessages.NotEmpty)
                             .WithName(FieldNames.PerformerSnils);

        RuleFor(p => p.Snils).Length(11)
                             .When(p => !string.IsNullOrWhiteSpace(p.Snils))
                             .WithMessage(ValidationMessages.LengthRange)
                             .WithName(FieldNames.PerformerSnils);

        RuleFor(p => p.Inn).Length(12)
                           .When(p => !string.IsNullOrWhiteSpace(p.Inn))
                           .WithMessage(ValidationMessages.LengthRange)
                           .WithName(FieldNames.PerformerInn);

        RuleFor(p => p.Surname).NotEmpty()
                               .WithMessage(ValidationMessages.NotEmpty)
                               .WithName(FieldNames.PerformerSurname);

        RuleFor(p => p.Surname).Length(1, 250)
                               .When(p => !string.IsNullOrWhiteSpace(p.Surname))
                               .WithMessage(ValidationMessages.LengthRange)
                               .WithName(FieldNames.PerformerSurname);

        RuleFor(p => p.Name).NotEmpty()
                            .WithMessage(ValidationMessages.NotEmpty)
                            .WithName(FieldNames.PerformerName);

        RuleFor(p => p.Name).Length(1, 250)
                            .When(p => !string.IsNullOrWhiteSpace(p.Name))
                            .WithMessage(ValidationMessages.LengthRange)
                            .WithName(FieldNames.PerformerName);

        RuleFor(p => p.Patronymic).NotEmpty()
                                  .WithMessage(ValidationMessages.NotEmpty)
                                  .WithName(FieldNames.PerformerPatronymic);

        RuleFor(p => p.Patronymic).Length(1, 250)
                                  .When(p => !string.IsNullOrWhiteSpace(p.Patronymic))
                                  .WithMessage(ValidationMessages.LengthRange)
                                  .WithName(FieldNames.PerformerPatronymic);

        RuleFor(p => p.Gender).IsInEnum()
                              .WithMessage(ValidationMessages.InvalidValue)
                              .WithName(FieldNames.PerformerGender);

        RuleFor(p => p.PassportSeries).NotEmpty()
                                      .WithMessage(ValidationMessages.NotEmpty)
                                      .WithName(FieldNames.PerformerPassportSeries);

        RuleFor(p => p.PassportSeries).Length(4)
                                      .When(p => !string.IsNullOrWhiteSpace(p.PassportSeries))
                                      .WithMessage(ValidationMessages.LengthRange)
                                      .WithName(FieldNames.PerformerPassportSeries);

        RuleFor(p => p.PassportNumber).NotEmpty()
                                      .WithMessage(ValidationMessages.NotEmpty)
                                      .WithName(FieldNames.PerformerPassportNumber);

        RuleFor(p => p.PassportNumber).Length(6)
                                      .When(p => !string.IsNullOrWhiteSpace(p.PassportNumber))
                                      .WithMessage(ValidationMessages.LengthRange)
                                      .WithName(FieldNames.PerformerPassportNumber);

        RuleFor(p => p.PassportIssuePlace).NotEmpty()
                                          .WithMessage(ValidationMessages.NotEmpty)
                                          .WithName(FieldNames.PerformerPassportIssuePlace);

        RuleFor(p => p.PassportIssuePlace).Length(1, 500)
                                          .When(p => !string.IsNullOrWhiteSpace(p.PassportIssuePlace))
                                          .WithMessage(ValidationMessages.LengthRange)
                                          .WithName(FieldNames.PerformerPassportIssuePlace);

        RuleFor(p => p.PassportDepartmentCode).NotEmpty()
                                              .WithMessage(ValidationMessages.NotEmpty)
                                              .WithName(FieldNames.PerformerPassportDepartmentCode);

        RuleFor(p => p.PassportDepartmentCode).Length(6)
                                              .When(p => !string.IsNullOrWhiteSpace(p.PassportDepartmentCode))
                                              .WithMessage(ValidationMessages.LengthRange)
                                              .WithName(FieldNames.PerformerPassportDepartmentCode);

        RuleFor(p => p.PassportBirthPlace).NotEmpty()
                                          .WithMessage(ValidationMessages.NotEmpty)
                                          .WithName(FieldNames.PerformerPassportBirthPlace);

        RuleFor(p => p.PassportBirthPlace).Length(1, 500)
                                          .When(p => !string.IsNullOrWhiteSpace(p.PassportBirthPlace))
                                          .WithMessage(ValidationMessages.LengthRange)
                                          .WithName(FieldNames.PerformerPassportBirthPlace);

        RuleFor(p => p.PassportRegistrationPlace).NotEmpty()
                                                 .WithMessage(ValidationMessages.NotEmpty)
                                                 .WithName(FieldNames.PerformerPassportRegistrationPlace);

        RuleFor(p => p.PassportRegistrationPlace).Length(1, 500)
                                                 .When(p => !string.IsNullOrWhiteSpace(p.PassportRegistrationPlace))
                                                 .WithMessage(ValidationMessages.LengthRange)
                                                 .WithName(FieldNames.PerformerPassportRegistrationPlace);

        RuleFor(p => p.PassportBirthDate).Must(p => p <= DateOnly.FromDateTime(DateTime.UtcNow))
                                         .WithMessage(ValidationMessages.DateInFuture)
                                         .WithName(FieldNames.PerformerPassportBirthDate);

        RuleFor(p => p.PassportIssueDate).Must(p => p <= DateOnly.FromDateTime(DateTime.UtcNow))
                                         .WithMessage(ValidationMessages.DateInFuture)
                                         .WithName(FieldNames.PerformerPassportIssueDate);

        RuleFor(p => p.PassportIssueDate).Must((model, issueDate) => issueDate >= model.PassportBirthDate)
                                         .WithMessage(ValidationMessages.DateBeforeBirthDate)
                                         .WithName(FieldNames.PerformerPassportIssueDate);
    }

    /// <inheritdoc/>
    public async Task ValidateAndThrowAsync(PerformerUpdationModel model,
                                            CancellationToken cancellationToken = default)
    {
        await this.ValidateAndThrowCustomAsync(model, cancellationToken);
    }
}