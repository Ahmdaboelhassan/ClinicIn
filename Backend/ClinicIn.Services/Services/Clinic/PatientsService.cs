using ClinicIn.Domain.Entities.Clinic;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Clinic;

public interface IPatientsService
{
    Task<ResultResponse<List<PatientDto>>> GetAll();
    Task<ResultResponse<PatientDto>> Get(int id);
    Task<ResultResponse<int>> Create(PatientDto model);
    Task<ResultResponse<int>> Edit(PatientDto model);
    Task<ResultResponse> Delete(int id);
}

// Patients are shared by all branches of a clinic. BranchId records where they were added.
public class PatientsService : IPatientsService
{
    private static readonly string[] Children = [nameof(Patient.Habits), nameof(Patient.ChronicDiseases)];

    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;
    private readonly IHttpContextAccessor _context;

    public PatientsService(IUnitOfWork unitOfWork, IStringLocalizer localizer, IHttpContextAccessor context)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
        _context = context;
    }

    public async Task<ResultResponse<List<PatientDto>>> GetAll()
        => ResultFactory.Success((await _unitOfWork.Patients.GetAll(p => true, Children)).OrderBy(p => p.Code).Select(ToDto).ToList());

    public async Task<ResultResponse<PatientDto>> Get(int id)
    {
        var patient = await _unitOfWork.Patients.Get(p => p.Id == id, Children);
        return patient is null
            ? ResultFactory.Error<PatientDto>(_localizer["PatientNotFound"], statusCode: StatusCodes.Status404NotFound)
            : ResultFactory.Success(ToDto(patient));
    }

    public async Task<ResultResponse<int>> Create(PatientDto model)
    {
        var last = await _unitOfWork.Patients.AsQueryable().MaxAsync(p => (int?)p.Code);
        var patient = new Patient { Code = (last ?? 0) + 1, BranchId = _context.HttpContext.GetCurrentUser().BranchId };
        Apply(patient, model);
        await _unitOfWork.Patients.AddAsync(patient);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(patient.Id);
    }

    public async Task<ResultResponse<int>> Edit(PatientDto model)
    {
        var patient = (await _unitOfWork.Patients.GetAllWithTracking(p => p.Id == model.Id, Children)).FirstOrDefault();
        if (patient is null)
            return ResultFactory.Error<int>(_localizer["PatientNotFound"], statusCode: StatusCodes.Status404NotFound);

        _unitOfWork.PatientHabits.DeleteRange(patient.Habits);
        _unitOfWork.PatientChronicDiseases.DeleteRange(patient.ChronicDiseases);
        Apply(patient, model);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(patient.Id);
    }

    public async Task<ResultResponse> Delete(int id)
    {
        var patient = await _unitOfWork.Patients.Get(id);
        if (patient is null)
            return ResultFactory.Error(_localizer["PatientNotFound"], statusCode: StatusCodes.Status404NotFound);

        _unitOfWork.Patients.Delete(patient);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success();
    }

    private static void Apply(Patient patient, PatientDto model)
    {
        patient.Name = model.Name.Trim();
        patient.NameEn = model.NameEn;
        patient.IsActive = model.IsActive;
        patient.Description = model.Description;
        patient.Email = model.Email;
        patient.Phone = model.Phone;
        patient.Gender = model.Gender;
        patient.Birthdate = model.Birthdate;
        patient.Address = model.Address;
        patient.Habits = model.Habits
            .Select(h => new PatientHabit { HabitTypeId = h.HabitTypeId, HabitStatusId = h.HabitStatusId, Notes = h.Notes }).ToList();
        patient.ChronicDiseases = model.ChronicDiseases
            .Select(d => new PatientChronicDisease { DiseaseId = d.DiseaseId, Notes = d.Notes }).ToList();
    }

    private static PatientDto ToDto(Patient p) => new()
    {
        Id = p.Id,
        Code = p.Code,
        Name = p.Name,
        NameEn = p.NameEn,
        IsActive = p.IsActive,
        Description = p.Description,
        Email = p.Email,
        Phone = p.Phone,
        Gender = p.Gender,
        Birthdate = p.Birthdate,
        Address = p.Address,
        Habits = p.Habits.Select(h => new PatientHabitDto { HabitTypeId = h.HabitTypeId, HabitStatusId = h.HabitStatusId, Notes = h.Notes }).ToList(),
        ChronicDiseases = p.ChronicDiseases.Select(d => new PatientChronicDiseaseDto { DiseaseId = d.DiseaseId, Notes = d.Notes }).ToList()
    };
}
