using AutoMapper;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Context;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete;

public class AppUserService : IAppUserService
{
    private readonly IMongoCollection<AppUser> _userCollection;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly IMapper _mapper;

    public AppUserService(IMapper mapper, IPasswordHasher<AppUser> passwordHasher, MongoDbContext dbContext)
    {
        _userCollection = dbContext.AppUsers;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<OperationResult> CreateAppUserAsync(CreateAppUserDto dto)
    {
        var value = _mapper.Map<AppUser>(dto);
        value.Email = Normalize(value.Email);

        if (await _userCollection.Find(x => x.Email == value.Email).AnyAsync())
            return new(false, "Bu e-posta adresi zaten kayıtlı.");

        value.PasswordHash = _passwordHasher.HashPassword(value, dto.Password!);
        value.SetCreateAudit();
        await _userCollection.InsertOneAsync(value);
        return new(true);
    }


    public async Task<bool> DeleteAppUserAsync(string id)
    {
        var result = await _userCollection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
    {
        var values = await _userCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultAppUserDto>>(values);
    }

    public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
    {
        var value = await _userCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdAppUserDto>(value);
    }

    public async Task<OperationResult> UpdateAppUserAsync(UpdateAppUserDto dto)
    {
        var existing = await _userCollection.Find(x => x.Id == dto.Id).FirstOrDefaultAsync();
        if (existing is null)
            return new(false, "Kullanıcı bulunamadı.");

        var value = _mapper.Map<AppUser>(dto);
        value.Email = Normalize(value.Email);

        if (await _userCollection.Find(x => x.Email == dto.Email && x.Id != value.Id).AnyAsync())
            return new(false, "Bu e-posta adresi zaten kayıtlı.");

        value.PasswordHash = string.IsNullOrEmpty(dto.Password)
            ? existing.PasswordHash
            : _passwordHasher.HashPassword(value, dto.Password);
        value.IsEmailConfirmed = existing.IsEmailConfirmed && existing.Email == value.Email;
        value.Role = existing.Role;
        value.CreatedAt = existing.CreatedAt;
        value.CreatedBy = existing.CreatedBy;
        value.SetUpdateAudit();

        await _userCollection.ReplaceOneAsync(x => x.Id == value.Id, value);
        return new(true);
    }

    public async Task<AppUser?> ValidateCredentialsAsync(string email, string password)
    {
        var normalized = Normalize(email);
        var user = await _userCollection
            .Find(x => x.Email == normalized && x.IsActive).FirstOrDefaultAsync();
        if (user is null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public async Task<OperationResult> UpdateProfileAsync(string id, UpdateProfileDto dto)
    {
        if (string.IsNullOrWhiteSpace(id))
            return new(false, "Kullanıcı bulunamadı.");
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Surname))
            return new(false, "Ad ve soyad zorunludur.");

        var existing = await _userCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (existing is null)
            return new(false, "Kullanıcı bulunamadı");

        if (!existing.IsActive)
            return new(false, "Hesabınız aktif değil.");

        existing.Name = dto.Name.Trim();
        existing.Surname = dto.Surname.Trim();
        existing.PhoneNumber = NormalizeOptional(dto.PhoneNumber);
        existing.Country = NormalizeOptional(dto.Country);
        existing.City = NormalizeOptional(dto.City);
        existing.Role = NormalizeOptional(dto.Role);
        existing.SetUpdateAudit();

        var result = await _userCollection.ReplaceOneAsync(x => x.Id == existing.Id, existing);
        if (result.MatchedCount == 0)
            return new(false, "Kullanıcı bulunamadı.");

        return new(true);
    }

    public async Task<OperationResult> ChangePasswordAsync(string id, string currentPassword, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(id))
            return new(false, "Kullanıcı bulunamadı.");

        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            return new(false, "Mevcut ve yeni şifre zorunludur.");

        var existing = await _userCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (existing is null)
            return new(false, "Kullanıcı bulunamadı.");

        if (!existing.IsActive)
            return new(false, "Hesabınız aktif değil.");

        var verifyResult = _passwordHasher.VerifyHashedPassword(existing, existing.PasswordHash, currentPassword);
        if (verifyResult == PasswordVerificationResult.Failed)
            return new(false, "Mevcut şifreniz hatalı.");

        if (currentPassword == newPassword)
            return new(false, "Yeni şifreniz mevcut şifrenizle aynı olamaz.");

        existing.PasswordHash = _passwordHasher.HashPassword(existing, newPassword);
        existing.SetUpdateAudit();

        var result = await _userCollection.ReplaceOneAsync(x => x.Id == existing.Id, existing);
        if (result.MatchedCount == 0)
            return new(false, "Kullanıcı bulunamadı.");

        return new(true);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();

    private static string? NormalizeOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
