using VetPax.Domain.Modules.AppointmentManagement.Aggregates;
using VetPax.Domain.Modules.AppointmentManagement.ReadModels;
using VetPax.Domain.Modules.AppointmentManagement.ValueObjects;

namespace VetPax.Domain.Modules.AppointmentManagement.Repositories;

public interface IAppointmentRepository
{
    Task<Appointment?> FindByIdAsync(
        AppointmentId appointmentId,
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        Appointment appointment,
        CancellationToken cancellationToken = default);

    Task<bool> HasOverlapAsync(
        AppointmentVeterinarianId veterinarianId,
        AppointmentSlot slot,
        AppointmentId? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgendaAppointmentEntry>> FindAgendaAsync(
        AppointmentVeterinarianId veterinarianId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Appointment>> FindByOwnerAsync(
        AppointmentOwnerId ownerId,
        CancellationToken cancellationToken = default);
    
    Task<bool> HasPetOverlapAsync(
        AppointmentPetId petId,
        AppointmentSlot slot,
        AppointmentId? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AppointmentSlot>> FindPendingPetSlotsAsync(
        AppointmentPetId petId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgendaAppointmentEntry>> FindClinicAgendaAsync(
        AppointmentClinicId clinicId,
        DateOnly from,
        DateOnly to,
        AppointmentVeterinarianId? veterinarianId = null,
        CancellationToken cancellationToken = default);
}