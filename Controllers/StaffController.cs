using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using StaffManagement.Data;
using StaffManagement.DTOs;
using StaffManagement.Models;

namespace StaffManagement.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class StaffController : ControllerBase
	{
        private readonly AppDbContext _context;
        public StaffController(AppDbContext context)
        {
            _context = context;
        }
       
        [HttpPost]
        public async Task<IActionResult> Create(staffInfo req)
        {
            try
            {
                _context.StaffInfo.Add(req);
                await _context.SaveChangesAsync();
                return Ok(req);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
     
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, staffInfo staff)
        {
            var existing = await _context.StaffInfo.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.FullName = staff.FullName;
            existing.Birthday = staff.Birthday;
            existing.Gender = staff.Gender;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

   
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var staff = await _context.StaffInfo.FindAsync(id);
            if (staff == null)
                return NotFound();

            _context.StaffInfo.Remove(staff);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("search")]
        public async Task<IActionResult> AdvancedSearch([FromBody] StaffInfoDto dto)
        {
            if (dto == null ||
                (string.IsNullOrWhiteSpace(dto.StaffID) &&
                 !dto.BirthdayFrom.HasValue &&
                 !dto.BirthdayTo.HasValue))
            {
                return BadRequest("At least one search criterion is required.");
            }

            var query = _context.StaffInfo.AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.StaffID))
            {
                query = query.Where(s => s.StaffID == dto.StaffID);
            }
            if (dto.BirthdayFrom.HasValue)
            {
                query = query.Where(s => s.Birthday >= dto.BirthdayFrom.Value);
            }
            if (dto.BirthdayTo.HasValue)
            {
                query = query.Where(s => s.Birthday <= dto.BirthdayTo.Value);
            }

            var result = await query.ToListAsync();
            return Ok(result);
        }



        [HttpPost("export/excel")]
        public async Task<IActionResult> ExportExcel(StaffInfoDto dto)
        {
            var query = _context.StaffInfo.AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.StaffID))
            {
                query = query.Where(s => s.StaffID.Equals(dto.StaffID));
            }
            else
            {
                if (dto.BirthdayFrom.HasValue)
                    query = query.Where(s => s.Birthday >= dto.BirthdayFrom.Value);

                if (dto.BirthdayTo.HasValue)
                    query = query.Where(s => s.Birthday <= dto.BirthdayTo.Value);
            }

            var result = await query.ToListAsync();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Staffs");

            // Headers
            sheet.Cells[1, 1].Value = "Staff ID";
            sheet.Cells[1, 2].Value = "Full Name";
            sheet.Cells[1, 3].Value = "Birthday";
            sheet.Cells[1, 4].Value = "Gender";
            int row = 2;
            foreach (var s in result)
            {
                sheet.Cells[row, 1].Value = s.StaffID;
                sheet.Cells[row, 2].Value = s.FullName;
                sheet.Cells[row, 3].Value = s.Birthday.ToString("yyyy-MM-dd");
                sheet.Cells[row, 4].Value = s.Gender == 1 ? "Male" : "Female";
                row++;
            }

            sheet.Cells[1, 1, row - 1, 4].AutoFitColumns();

            for (int col = 5; col <= sheet.Workbook.Worksheets[0].Cells.Columns; col++)
            {
                sheet.Column(col).Hidden = true;
            }

            return File(
                package.GetAsByteArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "StaffReport.xlsx"
            );
        }


    }
}

