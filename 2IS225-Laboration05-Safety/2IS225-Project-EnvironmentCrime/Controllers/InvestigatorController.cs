using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;

[Authorize(Roles = "Investigator")]
public class InvestigatorController : Controller
{
    private readonly IRepository _repository;
    private readonly IWebHostEnvironment _environment;

    public InvestigatorController(IRepository repository, IWebHostEnvironment environment)
    {
        _repository = repository;
        _environment = environment;
    }

    /// <summary>
    /// Displays detailed information about the errand.
    /// Investigators have access to the errands assigned to them.
    /// </summary>
    /// <param name="id">The ID of the errand.</param>
    public async Task<IActionResult> CrimeInvestigator(int id)
    {
        var errandExists = await _repository.ErrandExistsAsync(id);
        if (!errandExists)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(id);
            return RedirectToAction("StartInvestigator");
        }

        var employeeId = GetCurrentEmployeeId();
        var errandAssignedToEmployee = await _repository.IsErrandAssignedToEmployeeAsync(id, employeeId);
        if(!errandAssignedToEmployee)
        {
            return RedirectToAction("AccessDenied", "Home");
        }

        var viewmodel = new CrimeInvestigatorViewModel
        {
            ErrandId = id,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewmodel);
    }

    /// <summary>
    /// Displays a filtered list of errands.
    /// Investigators have access to the errands assigned to them.
    /// </summary>
    /// <param name="statusId">Optional filter by errand status.</param>
    /// <param name="refNumber">Optional filter by reference number (partial match).</param>
    public ViewResult StartInvestigator(string? statusId, string? refNumber)
    {
        var employeeId = GetCurrentEmployeeId();
        var errands = _repository.Errands.Where(errand => errand.EmployeeId == employeeId);
        var errandStatuses = _repository.ErrandStatuses;

        if (!string.IsNullOrWhiteSpace(statusId))
        {
            errands = errands.Where(e => e.StatusId == statusId);
        }

        if (!string.IsNullOrWhiteSpace(refNumber))
        {
            errands = errands.Where(e => e.RefNumber!.Contains(refNumber));
        }

        var viewModel = new StartInvestigatorViewModel
        {
            Errands = errands,
            ErrandStatuses = errandStatuses,

            // Selected filters
            SelectedStatusId = statusId,
            RefNumber = refNumber
        };
        return View(viewModel);
    }

    /// <summary>
    /// Updates the events, information, status, pictures, and samples assigned to an errand.
    /// Validates the errand saving changes.
    /// </summary>
    /// <param name="errandId">The ID of the errand to update.</param>
    /// <param name="events">Appends additional actions taken by the investigator.</param>
    /// <param name="information">Appends additional information related to the errand.</param>
    /// <param name="statusId">New status ID to assign.</param>
    /// <param name="loadSample">File upload for a sample related to the errand.</param>
    /// <param name="loadImage">File upload for an image related to the errand.</param>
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
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(errandId);
            return RedirectToAction("StartInvestigator");
        }

        if (!string.IsNullOrWhiteSpace(events))
        {
            errand.InvestigatorAction += string.IsNullOrWhiteSpace(errand.InvestigatorAction)
                ? $"{events.Trim()}"
                : $"\n{events.Trim()}";
        }

        if (!string.IsNullOrWhiteSpace(information))
        {
            errand.InvestigatorInfo += string.IsNullOrWhiteSpace(errand.InvestigatorInfo)
                ? $"{information.Trim()}"
                : $"\n{information.Trim()}";
        }

        if (!string.IsNullOrWhiteSpace(statusId))
        {
            var statusExists = await _repository.ErrandStatusExistsAsync(statusId);
            if (!statusExists)
            {
                TempData[TempDataKeys.ErrorMessage] = Messages.StatusNotAllowed(statusId);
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

        var success = await _repository.UpdateErrandAsync(errand);
        if (!success)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandDbSaveFailed;
        }

        return RedirectToAction("CrimeInvestigator", new { id = errandId });
    }

    #region Helper Methods
    /// <summary>
    /// Uploads a sample file and saves it to the database.
    /// </summary>
    /// <param name="errandId">The ID of the errand to associate the sample with.</param>
    /// <param name="file">The uploaded sample file.</param>
    /// <returns>
    /// A tuple indicating success or failure, with an error message if applicable.
    /// </returns>
    private async Task<(bool Success, string? ErrorMessage)> UploadAndSaveSample(int errandId, IFormFile file)
    {
        var fileName = UploadFile("ErrandSamples", file);
        if (string.IsNullOrEmpty(fileName))
            return (false, Messages.SampleUploadFailed);

        var sample = new Sample { ErrandId = errandId, SampleName = fileName };
        sample = await _repository.CreateSampleAsync(sample);
        return sample is null
            ? (false, Messages.SampleDbSaveFailed)
            : (true, null);
    }

    /// <summary>
    /// Uploads an image file and saves it to the database.
    /// </summary>
    /// <param name="errandId">The ID of the errand to associate the image with.</param>
    /// <param name="file">The uploaded image file.</param>
    /// <returns>
    /// A tuple indicating success or failure, with an error message if applicable.
    /// </returns>
    private async Task<(bool Success, string? ErrorMessage)> UploadAndSavePicture(int errandId, IFormFile file)
    {
        var fileName = UploadFile("ErrandImages", file, ".jpg", ".jpeg", ".png", ".gif", ".bmp");
        if (string.IsNullOrEmpty(fileName))
            return (false, Messages.ImageUploadFailed);

        var picture = new Picture { ErrandId = errandId, PictureName = fileName };
        picture = await _repository.CreatePictureAsync(picture);
        return picture is null
            ? (false, Messages.ImageDbSaveFailed)
            : (true, null);
    }

    /// <summary>
    /// Handles the upload of a file to a specified folder with optional extension validation.
    /// </summary>
    /// <param name="folderName">The target folder for the uploaded file.</param>
    /// <param name="file">The file to upload.</param>
    /// <param name="allowedExtensions">Optional list of allowed file extensions.</param>
    /// <returns>
    /// The unique file name if successful; otherwise, <c>string.Empty</c>.
    /// </returns>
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

    /// <summary>
    /// Retrieves the current user's EmployeeId.
    /// </summary>
    /// <returns>EmployeeId, or <c>null</c> if not available.</returns>
    private string? GetCurrentEmployeeId()
    {
        var employeeId = User.Identity?.Name;
        return employeeId;
    }
    #endregion
}
