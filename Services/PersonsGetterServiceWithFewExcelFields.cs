using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO.PersonDTO;

namespace Services;

public class PersonsGetterServiceWithFewExcelFields : IPersonsGetterService
{
    private readonly PersonsGetterService _personsGetterService;

    public PersonsGetterServiceWithFewExcelFields(PersonsGetterService personsGetterService)
    {
        _personsGetterService = personsGetterService;
    }
    
    public async Task<List<PersonResponse>> GetAllPersons()
    {
        return await _personsGetterService.GetAllPersons();
    }

    public async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
    {
        return await _personsGetterService.GetPersonByPersonID(personID);
    }

    public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
    {
        return await _personsGetterService.GetFilteredPersons(searchBy, searchString);
    }

    public async Task<MemoryStream> GetPersonsCSV()
    {
        return await _personsGetterService.GetPersonsCSV();
    }

    public async Task<MemoryStream> GetPersonsExcel()
    {
        MemoryStream memoryStream = new MemoryStream();
        using (ExcelPackage excelPackage = new ExcelPackage())
        {
            ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("PersonsSheet");

            workSheet.Cells["A1"].Value = "Person Name";
            workSheet.Cells["B1"].Value = "Age";
            workSheet.Cells["C1"].Value = "Gender";

            using (ExcelRange headerCells = workSheet.Cells["A1:C1"])
            {
                headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                headerCells.Style.Font.Bold = true;
            }

            int row = 2;

            List<PersonResponse> persons = await GetAllPersons();       

            foreach (PersonResponse person in persons)
            {
                workSheet.Cells[row, 1].Value = person.PersonName;
                if (person.DateOfBirth.HasValue)
                    workSheet.Cells[row, 2].Value = person.DateOfBirth.Value.ToString("dd-MM-yyyy");
                workSheet.Cells[row, 3].Value = person.Age;

                row++;
            }

            workSheet.Cells[$"A1:C{row}"].AutoFitColumns();

            await excelPackage.SaveAsAsync(memoryStream);
        }

        memoryStream.Position = 0;
        return memoryStream;
    }
}