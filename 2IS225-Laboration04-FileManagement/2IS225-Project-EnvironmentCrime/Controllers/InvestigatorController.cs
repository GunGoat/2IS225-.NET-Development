using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;

public class InvestigatorController : Controller
{
    private readonly IRepository _repository;
    private readonly IWebHostEnvironment _environment;
    public InvestigatorController(IRepository repository, IWebHostEnvironment environment)
    {
        _repository = repository;
        _environment = environment;
    }

    public async Task<IActionResult> CrimeInvestigator(int id)
    {
        var errand = await _repository.GetErrandByIdAsync(id);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with ID '{id}' was not found.";
            return RedirectToAction("StartInvestigator");
        }

        var viewmodel = new CrimeInvestigatorViewModel
        {
            ErrandId = id,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewmodel);
    }

    public ViewResult StartInvestigator()
    {
        var viewModel = new StartInvestigatorViewModel
        {
            Errands = _repository.Errands,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateErrand(
        int errandId, 
        string events, 
        string information,
        string statusId, 
        IFormFile loadSample, 
        IFormFile loadImage)
    {
        var errand = await _repository.GetErrandByIdAsync(errandId);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with ID '{errandId}' not found.";
            return RedirectToAction("StartInvestigator");
        }

        if (!string.IsNullOrEmpty(events))
        {
            errand.InvestigatorAction += string.IsNullOrEmpty(errand.InvestigatorAction)
                ? $"{events.Trim()}"
                : $"\n{events.Trim()}";
        }

        if (!string.IsNullOrEmpty(information))
        {
            errand.InvestigatorInfo += string.IsNullOrEmpty(errand.InvestigatorInfo) 
                ? $"{information.Trim()}" 
                : $"\n{information.Trim()}";
        }

        if(!string.IsNullOrEmpty(statusId))
        {
            if(!_repository.ErrandStatuses.Any(status => status.StatusId == statusId))
            {
                TempData[TempDataKeys.ErrorMessage] = $"Invalid status ID '{statusId}'";
                return RedirectToAction("CrimeInvestigator", new { id = errandId });
            }
            errand.StatusId = statusId;
        }

        if (loadSample is not null)
        {
            var result = await UploadAndSaveSample(errandId, loadSample);
            if (!result.Success)
            {
                TempData[TempDataKeys.ErrorMessage] = result.ErrorMessage;
                return RedirectToAction("CrimeInvestigator", new { id = errandId });
            }
        }

        if (loadImage is not null)
        {
            var result = await UploadAndSavePicture(errandId, loadImage);
            if (!result.Success)
            {
                TempData[TempDataKeys.ErrorMessage] = result.ErrorMessage;
                return RedirectToAction("CrimeInvestigator", new { id = errandId });
            }
        }

        var updatedErrand = await _repository.UpdateErrandAsync(errand);
        if (updatedErrand is not null)
        {
            return RedirectToAction("CrimeInvestigator", new { id = errandId });
        }

        return StatusCode(500, "An error occurred while processing your request. Please try again later.");
    }

    private async Task<(bool Success, string? ErrorMessage)> UploadAndSaveSample(int errandId, IFormFile file)
    {
        var fileName = UploadFile("ErrandSamples", file);
        if (string.IsNullOrEmpty(fileName))
            return (false, "Sample file upload failed.");

        var sample = new Sample { ErrandId = errandId, SampleName = fileName };
        sample = await _repository.CreateSampleAsync(sample);
        return sample is null
            ? (false, "Sample failed to be added to the database.")
            : (true, null);
    }

    private async Task<(bool Success, string? ErrorMessage)> UploadAndSavePicture(int errandId, IFormFile file)
    {
        var fileName = UploadFile("ErrandImages", file, ".jpg", ".jpeg", ".png", ".gif", ".bmp");
        if (string.IsNullOrEmpty(fileName))
            return (false, "Image upload failed. Allowed formats: .jpg, .jpeg, .png, .gif, .bmp.");

        var picture = new Picture { ErrandId = errandId, PictureName = fileName };
        picture = await _repository.CreatePictureAsync(picture);
        return picture is null
            ? (false, "Image failed to be added to the database.")
            : (true, null);
    }

    private string? UploadFile(string folderName, IFormFile file, params string[] allowedExtensions)
    {
        if (file is null || file.Length == 0)
            return string.Empty;

        var extension = Path.GetExtension(file.FileName);
        if (allowedExtensions.Length > 0 && !allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            return string.Empty;

        var folderPath = Path.Combine(_environment.WebRootPath, folderName);
        Directory.CreateDirectory(folderPath); // Will only create if it doesn't exist

        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(folderPath, uniqueFileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        file.CopyTo(stream);

        return uniqueFileName;
    }
}
