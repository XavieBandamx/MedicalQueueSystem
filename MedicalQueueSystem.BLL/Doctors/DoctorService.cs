using MedicalQueueSystem.BLL.Doctors;
using MedicalQueueSystem.DAL.Doctors;
using MedicalQueueSystem.Entity.Models;
using MedicalQueueSystem.BLL.Exceptions;
namespace MedicalQueueSystem.BLL.Doctors;
public sealed class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;

    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }
    public async Task<IEnumerable<Doctor>> GetAllAsync()
    {
        return await _doctorRepository.GetAllAsync();
    }
    public async Task<IEnumerable<Doctor>> GetDoctorsByClinicAsync(Guid clinicId)
    {
        try
        {
            return await _doctorRepository.GetByClinicIdAsync(clinicId);
        }
        catch (Exception ex)
        {
            throw new Exception("No se pudieron recuperar los doctores de la clínica.", ex);
        }
    }

    public async Task<Doctor?> GetByIdAsync(Guid id)
    {
        try
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor == null) throw new BusinessException("El médico solicitado no existe.");
            return doctor;
        }
        catch (BusinessException) { throw; }
        catch (Exception ex)
        {
            throw new Exception($"Error crítico al obtener el médico {id}.", ex);
        }
    }

    public async Task<Guid> CreateDoctorAsync(Doctor doctor, Guid clinicId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
                throw new BusinessException("El nombre del médico es obligatorio.");

            // 1. Verificar si ya existe por cédula
            var existingDoctor = await _doctorRepository.GetByLicenseAsync(doctor.LicenseNumber);

            if (existingDoctor == null)
            {
                // 2. Si es nuevo, inicializar y crear
                doctor.Id = Guid.NewGuid();
                doctor.JoinedAt = DateTime.UtcNow;
                return await _doctorRepository.CreateAsync(doctor, clinicId);
            }

            // 3. Si ya existe, solo vincular a la clínica actual
            await _doctorRepository.AssignToClinicAsync(existingDoctor.Id, clinicId);
            return existingDoctor.Id;
        }
        catch (BusinessException) { throw; }
        catch (Exception ex)
        {
            throw new Exception("Error al procesar el registro del médico.", ex);
        }
    }
    public async Task<bool> DeleteDoctorFromClinicAsync(Guid doctorId, Guid clinicId)
    {
        try
        {
            var deletedRelation = await _doctorRepository.RemoveFromClinicAsync(doctorId, clinicId);
            return deletedRelation;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al desvincular al médico de la clínica.", ex);
        }
    }
    public async Task<Doctor?> GetByLicenseAsync(string licenseNumber)
    {
        try
        {
            var doctor = await _doctorRepository.GetByLicenseAsync(licenseNumber);
            return doctor;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al desvincular al médico de la clínica.", ex);
        }
    }

    public async Task<bool> UpdateDoctorAsync(Doctor doctor)
    {
        try
        {
            var existing = await _doctorRepository.GetByIdAsync(doctor.Id);
            if (existing == null) throw new BusinessException("No se puede actualizar: El médico no existe.");

            return await _doctorRepository.UpdateAsync(doctor);
        }
        catch (BusinessException) { throw; }
        catch (Exception ex)
        {
            throw new Exception("Ocurrió un error inesperado al actualizar los datos del médico.", ex);
        }
    }

    public async Task<bool> DeleteDoctorAsync(Guid id)
    {
        try
        {
            var result = await _doctorRepository.DeleteAsync(id);
            if (!result) throw new BusinessException("No se pudo eliminar el médico. Es posible que no exista.");
            return result;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar el médico. Verifique si tiene tickets o colas asignadas.", ex);
        }
    }
    public async Task RegisterDoctorInClinic(Doctor doctor, Guid clinicId)
    {
        var existingDoctor = await _doctorRepository.GetByLicenseAsync(doctor.LicenseNumber);
        if (existingDoctor == null)
        {
            await _doctorRepository.CreateAsync(doctor, clinicId);
        }
        else
        {
            await _doctorRepository.AssignToClinicAsync(existingDoctor.Id, clinicId);
        }
    }
}