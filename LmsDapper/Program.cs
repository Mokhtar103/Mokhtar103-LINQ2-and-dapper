using ClosedXML.Excel;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using LmsLinq.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RepoDb;
using System.Data;
using System.Diagnostics;
using System.Globalization;

var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .AddEnvironmentVariables()
                    .Build();


string connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? throw new InvalidOperationException("Missing connection string");

using var connection = new SqlConnection(connectionString);

#region D01



//async Task<IEnumerable<CourseRow>> SearchCourses(
//    string? departmentCode,
//    string? titleText,
//    int? minimumHours,
//    int pageNumber)
//{
//    string sql = @"
//        SELECT
//            c.Code,
//            c.Title,
//            c.CreditHours,
//            d.Name AS DepartmentName
//        FROM academic.Courses c
//        INNER JOIN academic.Departments d ON c.DepartmentId = d.Id
//        WHERE 1 = 1";

//    var parameters = new DynamicParameters();

//    if (!string.IsNullOrWhiteSpace(departmentCode))
//    {
//        sql += " AND d.Code = @DepartmentCode";
//        parameters.Add("DepartmentCode", departmentCode);
//    }

//    if (!string.IsNullOrWhiteSpace(titleText))
//    {
//        sql += " AND c.Title LIKE @TitleText";
//        parameters.Add("TitleText", $"%{titleText}%");
//    }

//    if (minimumHours.HasValue)
//    {
//        sql += " AND c.CreditHours >= @MinimumHours";
//        parameters.Add("MinimumHours", minimumHours.Value);
//    }

//    int pageSize = 10;

//    sql += @"
//        ORDER BY c.Title, c.Id
//        OFFSET @Offset ROWS
//        FETCH NEXT @PageSize ROWS ONLY";

//    parameters.Add("Offset", (pageNumber - 1) * pageSize);
//    parameters.Add("PageSize", pageSize);

//    return await connection.QueryAsync<CourseRow>(sql, parameters);
//}

//var page1 = await SearchCourses(
//    departmentCode: "CS",
//    titleText: "data",
//    minimumHours: 3,
//    pageNumber: 1
//);

//var page2 = await SearchCourses(
//    departmentCode: null,
//    titleText: null,
//    minimumHours: null,
//    pageNumber: 2
//);

//Console.WriteLine("===== PAGE 1 =====");

//foreach (var course in page1)
//{
//    Console.WriteLine(
//        $"{course.Code} | {course.Title} | {course.CreditHours} | {course.DepartmentName}");
//}

//Console.WriteLine("\n===== PAGE 2 =====");

//foreach (var course in page2)
//{
//    Console.WriteLine(
//        $"{course.Code} | {course.Title} | {course.CreditHours} | {course.DepartmentName}");
//}

//public class CourseRow
//{
//    public string Code { get; set; }
//    public string Title { get; set; }
//    public decimal CreditHours { get; set; }
//    public string DepartmentName { get; set; }
//}



#endregion

#region D02

//string email1 = "ahmed.thompson.026@faculty.northbridge.edu";
//string email2 = "ghost@simulation.academy";

//var sql = """
//    SELECT Id, FirstName, Status
//    FROM [identity].[Users]
//    WHERE Email = @Email;
//    """;

//var parameters = new DynamicParameters();

//parameters.Add("Email", email1);

//var user = await connection.QuerySingleOrDefaultAsync<LoginUser>(sql, parameters);

//if (user is not null)
//{
//    Console.WriteLine($"Welcome {user.FirstName}");
//}
//else
//{
//    Console.WriteLine("Wrong e-mail or password");
//}

//public class LoginUser
//{
//    public int Id { get; set; }
//    public string FirstName { get; set; }
//    public string Status { get; set; }
//}

//// Why SingleOrDefault Not FirstOrDefault ?
//// Because email should identify exactly one user (unique)
//// if there is two users with the same email it will throw exception
//// which will alert me that the email is not unique and there is a problem
//// while FirstOrDefault expect multiple emails but returns the first user
#endregion

#region D03


//string courseCode = "CS999";

//var courseCheck = """
//    SELECT Id
//    FROM academic.Courses
//    WHERE Code = @Code
//    """;

//var course = await connection.QueryFirstOrDefaultAsync<CourseSearch>(
//    courseCheck,
//    new { Code = courseCode }
//);

//int courseId;

//if (course is not null)
//{
//    courseId = course.Id;
//    Console.WriteLine($"CS999 already exists (Id {courseId})");
//}
//else
//{
//    string insertSql = """
//        INSERT INTO academic.Courses
//            (Code, Title, CreditHours, DepartmentId)
//        OUTPUT INSERTED.Id
//        VALUES
//            (@Code, @Title, @CreditHours,
//             (SELECT Id FROM academic.Departments WHERE Code = @DepartmentCode))
//        """;

//    courseId = await connection.ExecuteScalarAsync<int>(
//        insertSql,
//        new
//        {
//            Code = "CS999",
//            Title = "Cloud Security",
//            CreditHours = 3,
//            DepartmentCode = "CS"
//        }
//    );

//    Console.WriteLine($"created CS999, Id {courseId}");
//}

//string updateSql = """
//    UPDATE academic.Courses
//    SET Title = @Title,
//        CreditHours = @CreditHours
//    WHERE Id = @Id
//      AND (Title <> @Title OR CreditHours <> @CreditHours)
//    """;

//int rowsAffected = await connection.ExecuteAsync(
//    updateSql,
//    new
//    {
//        Id = courseId,
//        Title = "Cloud Security Engineering",
//        CreditHours = 4
//    }
//);

//Console.WriteLine(rowsAffected == 0
//    ? "0 rows updated: already up to date"
//    : $"{rowsAffected} row updated");

//string verifySql = """
//    SELECT Code, Title, CreditHours
//    FROM academic.Courses
//    WHERE Id = @Id
//    """;

//var verifiedCourse = await connection.QuerySingleAsync<CourseDetails>(
//    verifySql,
//    new { Id = courseId }
//);

//Console.WriteLine(
//    $"{verifiedCourse.Code} | {verifiedCourse.Title} | {verifiedCourse.CreditHours} h"
//);

//public record CourseSearch(int Id);

//public class CourseDetails
//{
//    public string Code { get; set; }
//    public string Title { get; set; }
//    public int CreditHours { get; set; }
//}
#endregion

#region D04

//int status = 1;

//var currentTermSql = """
//    SELECT Top(1) Id
//    FROM delivery.AcademicTerms
//    WHERE Status = @Status
//    ORDER BY StartDate DESC, Id DESC
//    """;

//var currentTermId = await connection.QueryFirstOrDefaultAsync<int?>(currentTermSql, new
//{
//    Status = status
//});


//var countSql = """
//    SELECT
//    (SELECT COUNT(*)
//    FROM [identity].[StudentProfiles] s
//    JOIN [identity].[Users] u
//    ON s.UserId = u.Id
//    WHERE u.IsDeleted = 0 AND u.Status = 1) AS ActiveStudents,

//    (SELECT COUNT(*)
//    FROM delivery.Sections
//    WHERE TermId = @TermId AND Status = 1) AS OpenSections,

//    (SELECT COUNT(*)
//    FROM finance.Invoices
//    WHERE TotalAmount > PaidAmount) AS UnpaidInvoices
//    """;

//var dashboard = await connection.QuerySingleAsync<Dashboard>(countSql, new
//{
//    TermId = currentTermId
//});

//Console.WriteLine(
//    $"{dashboard.ActiveStudents} | {dashboard.OpenSections} | {dashboard.UnpaidInvoices}"
//);

//record Dashboard(int ActiveStudents, int OpenSections, int UnpaidInvoices);



#endregion

#region D05

//var stopwatch = Stopwatch.StartNew();

//int status = 1;

//var currentTermSql = """
//    SELECT Top(1) Id
//    FROM delivery.AcademicTerms
//    WHERE Status = @Status
//    ORDER BY StartDate DESC, Id DESC
//    """;

//var currentTermId = await connection.QueryFirstOrDefaultAsync<int?>(currentTermSql, new
//{
//    Status = status
//});

//var sections = await connection.QueryAsync<Section>(
//"SELECT * FROM delivery.Sections WHERE TermId = @TermId",
//new { TermId = currentTermId });

//foreach (var section in sections)
//{
//    var course = await connection.QueryFirstAsync<Course>(
//    "SELECT * FROM academic.Courses WHERE Id = @Id",
//    new { Id = section.CourseId });
//    var students = await connection.ExecuteScalarAsync<int>(
//    "SELECT COUNT(*) FROM delivery.Enrollments WHERE SectionId = @Id",
//    new { Id = section.Id });
//    stopwatch.Stop();
//    Console.WriteLine($"{section.SectionCode} | {course.Code} | {course.Title} | {students} | took {stopwatch.ElapsedMilliseconds} ms");
//}

// Problem?

// the code has the N + 1 query problem
// if the term contains n sections
// the code executes n queries to get each section course and section students
// the bigger the term gets -> more trips to database -> bad preformance and slow code 


// Optimized Solution

//var newStopwatch = Stopwatch.StartNew();

//var optimizedSql = """
//        SELECT
//    	s.SectionCode,
//    	c.Code AS CourseCode,
//    	c.Title AS CourseTitle,
//    	(SELECT COUNT(*)
//    	FROM delivery.Enrollments WHERE SectionId = s.Id) AS Students
//    FROM delivery.Sections s
//    JOIN academic.Courses c
//    ON s.CourseId = c.Id
//    WHERE s.TermId = @TermId
//    """;



//var result = await connection.QueryAsync<SectionReport>(optimizedSql, new
//{
//    TermId = currentTermId
//});
//newStopwatch.Stop();

//// old version : 278 ms
//// new version : 77 ms

//foreach (var item in result)
//{
//    Console.WriteLine(
//        $"{item.SectionCode} | {item.CourseCode} | {item.CourseTitle}" +
//        $" | {item.Students} | took {newStopwatch.ElapsedMilliseconds} ms"
//    );
//}

//public record SectionReport(string SectionCode, string CourseCode, string CourseTitle, int Students);

#endregion

#region D06

//int status = 1;

//var currentTermSql = """
//    SELECT Top(1) Id
//    FROM delivery.AcademicTerms
//    WHERE Status = @Status
//    ORDER BY StartDate DESC, Id DESC
//    """;

//var currentTermId = await connection.QueryFirstOrDefaultAsync<int?>(currentTermSql, new
//{
//    Status = status
//});

//string sectionCoursesSql = """
//    SELECT s.*, c.*
//    FROM delivery.Sections s
//    INNER JOIN academic.Courses c
//    ON s.CourseId = c.Id
//    WHERE s.TermId = @TermId
//    """;

//var sections = await connection.QueryAsync<Section, Course, Section>(
//    sectionCoursesSql,
//    (section, course) =>
//    {
//        section.Course = course;
//        return section;
//    },
//    new { TermId = currentTermId }
//    );

//// Dapper uses Id as the default splitOn When splitOn is ignored
//// it detects the second column's id as the beginning of course object
//// which means sections columns must come followed by course columns

//foreach (var section in sections)
//{
//    Console.WriteLine($"{section.SectionCode} => {section.Course.Title}");
//}

#endregion

#region D07

//int status = 1;

//var currentTermSql = """
//    SELECT Top(1) Id
//    FROM delivery.AcademicTerms
//    WHERE Status = @Status
//    ORDER BY StartDate DESC, Id DESC
//    """;

//var currentTermId = await connection.QueryFirstOrDefaultAsync<int?>(currentTermSql, new
//{
//    Status = status
//});

//string biggestUnpaidInvoicesSql = """
//    SELECT TOP (10)
//        i.*,
//        s.StudentNumber,
//        s.UserId,
//        u.FirstName,
//        u.LastName,
//        u.Email
//    FROM finance.Invoices i
//    INNER JOIN [identity].StudentProfiles s ON i.StudentId = s.Id
//    INNER JOIN [identity].Users u ON s.UserId = u.Id
//    WHERE i.TermId = @TermId
//      AND i.PaidAmount < i.TotalAmount
//    ORDER BY (i.TotalAmount - i.PaidAmount) DESC, i.Id
//    """;

//var invoices = await connection.QueryAsync<Invoice, StudentProfile, User, Invoice>(
//    biggestUnpaidInvoicesSql,
//    (invoice, student, user) =>
//    {
//        student.User = user;
//        invoice.Student = student;

//        return invoice;
//    },
//    new {TermId = currentTermId},
//    splitOn: "StudentNumber,FirstName"
//    );

//foreach (var invoice in invoices)
//{
//    decimal remaining = invoice.TotalAmount - invoice.PaidAmount;

//    string fullName = $"{invoice.Student.User.FirstName} {invoice.Student.User.LastName}";

//    Console.WriteLine(
//        $"{invoice.InvoiceNumber} | " +
//        $"{invoice.Student.StudentNumber} | " +
//        $"{fullName} | " +
//        $"{invoice.Student.User.Email} | " +
//        $"{remaining}"
//    );
//}

// Without splitOn, dapper uses Id as default split column
// it would look for id columns to determine where the next object starts
// and since in our query studentprofile starts at StudentNumber and User starts at FirstName,
// the default split would produce incorrect mapping
// so we determine the splits explicitly

#endregion

#region D08

//static async Task TakePaymentAsync(
//    SqlConnection connection,
//    decimal amount)
//{
//    if (amount <= 0)
//    {
//        Console.WriteLine("rejected: amount must be more than 0");
//        return;
//    }

//    await connection.OpenAsync();

//    string findInvoiceSql = """
//        SELECT TOP (1) *
//        FROM finance.Invoices
//        WHERE TotalAmount > PaidAmount
//        ORDER BY IssuedAtUtc ASC, Id ASC
//        """;

//    var invoice = await connection.QueryFirstOrDefaultAsync<Invoice>(
//        findInvoiceSql
//    );

//    if (invoice is null)
//    {
//        Console.WriteLine("No unpaid invoices found");
//        return;
//    }

//    decimal remaining = invoice.TotalAmount - invoice.PaidAmount;

//    int paymentMethodId = 1;
//    int userId = 3;


//    using var transaction = connection.BeginTransaction();

//    try
//    {
//        string insertPaymentSql = """
//            INSERT INTO finance.Payments
//                (InvoiceId, Amount, CreatedAtUtc, PaymentMethodId, CreatedByUserId)
//            OUTPUT INSERTED.Id
//            VALUES
//                (@InvoiceId, @Amount, GETDATE(), @PaymentMethodId, @UserId)
//            """;

//        var paymentId = await connection.ExecuteScalarAsync<int>(
//            insertPaymentSql,
//            new
//            {
//                InvoiceId = invoice.Id,
//                Amount = amount,
//                PaymentMethodId = paymentMethodId,
//                UserId = userId

//            },
//            transaction
//            );

//        string updateInvoiceSql = """
//            UPDATE finance.Invoices
//            SET PaidAmount = PaidAmount + @Amount
//            WHERE Id = @Id
//              AND TotalAmount - PaidAmount >= @Amount
//            """;

//        int rowsAffected = await connection.ExecuteAsync(
//            updateInvoiceSql,
//            new
//            {
//                Id = invoice.Id,
//                Amount = amount
//            },
//            transaction
//        );

//        if (rowsAffected == 0)
//        {
//            transaction.Rollback();

//            int paymentCount = await connection.ExecuteScalarAsync<int>(
//                """
//                SELECT COUNT(*)
//                FROM finance.Payments
//                WHERE InvoiceId = @InvoiceId
//                """,
//                new { InvoiceId = invoice.Id }
//            );

//            Console.WriteLine(
//                $"rolled back: payment is more than the remaining amount (payments still {paymentCount})"
//            );

//            return;
//        }

//        decimal newRemaining = remaining - amount;
//        int status = 1;

//        if (newRemaining == 0)
//        {
//            await connection.ExecuteAsync(
//                """
//                UPDATE finance.Invoices
//                SET Status = @Status
//                WHERE Id = @Id
//                """,
//                new
//                {
//                    Id = invoice.Id,
//                    Status = status
//                },
//                transaction
//            );

//            transaction.Commit();

//            Console.WriteLine(
//                $"payment {paymentId} recorded, invoice {invoice.InvoiceNumber} is fully paid"
//            );
//        }
//        else
//        {
//            transaction.Commit();

//            Console.WriteLine(
//                $"payment {paymentId} recorded, remaining {newRemaining} EGP"
//            );
//        }
//    }
//    catch
//    {
//        transaction.Rollback();
//        throw;
//    }
//    finally
//    {
//        await connection.CloseAsync();
//    }
//}

//await TakePaymentAsync(connection, 500m);

//// Get remaining amount
//string remainingSql = """
//    SELECT TOP (1) TotalAmount - PaidAmount
//    FROM finance.Invoices
//    WHERE TotalAmount > PaidAmount
//    ORDER BY IssuedAtUtc ASC, Id ASC
//    """;

//decimal remaining = await connection.ExecuteScalarAsync<decimal>(
//    remainingSql
//);

//// Pay too much
//await TakePaymentAsync(connection, remaining + 1m);

//// Pay zero
//await TakePaymentAsync(connection, 0m);

//// Pay exactly the remaining amount
//remaining = await connection.ExecuteScalarAsync<decimal>(
//    remainingSql
//);

//await TakePaymentAsync(connection, remaining);
#endregion

#region D09

//string courseCode = "CS101";
//int minEnrollments = 20;

//var enrollmentsSql = """
//    SELECT
//    	t.TermCode,
//    	 SUM(CASE WHEN es.Code = 'ENROLLED' THEN 1 ELSE 0 END) AS Enrolled,
//         SUM(CASE WHEN es.Code = 'COMPLETED' THEN 1 ELSE 0 END) AS Completed,
//         SUM(CASE WHEN es.Code = 'FAILED' THEN 1 ELSE 0 END) AS Failed,
//         AVG(e.FinalScore) AS AverageScore
//    FROM [delivery].[Enrollments] e
//    INNER JOIN [delivery].[Sections] s
//    ON e.SectionId = s.Id
//    INNER JOIN [academic].[Courses] c
//    ON s.CourseId = c.Id
//    INNER JOIN [delivery].[AcademicTerms] t
//    ON s.TermId = t.Id
//    INNER JOIN [ref].[EnrollmentStatuses] es
//    ON e.EnrollmentStatusId = es.Id
//    WHERE c.Code = @CourseCode
//    GROUP BY t.TermCode
//    HAVING COUNT(*) > @MinEnrollments
//    """;

//var termStats = await connection.QueryAsync<TermStats>(
//    enrollmentsSql,
//    new
//    {
//        CourseCode = courseCode,
//        MinEnrollments = minEnrollments,
//    }
//);

//foreach (var term in termStats)
//{
//    Console.WriteLine(
//        $"{term.TermCode} | {term.Enrolled} | {term.Completed} | " +
//        $"{term.Failed} | {term.AverageScore:F2}"
//    );
//}

//public record TermStats(string TermCode, int Enrolled, int Completed, int Failed, decimal? AverageScore);

#endregion

#region D10

//string[] codes = { "CS999", "OLD101", "OLD102" };

//string retiredCoursesSql = """
//    Update [academic].[Courses]
//    SET IsActive = 0
//    WHERE Code IN @Codes AND IsActive = 1 
//    """;

//int updatedCourses = await connection.ExecuteAsync(retiredCoursesSql, new { Codes = codes });

//Console.WriteLine($"{updatedCourses} course retired");
#endregion

#region B01

GlobalConfiguration
    .Setup()
    .UseSqlServer();

string getStudentNumbersql = """
    SELECT StudentNumber
    FROM [identity].StudentProfiles
    """;

var existingStudentNumbers = (await Dapper.SqlMapper.QueryAsync<string>(
    connection,
    getStudentNumbersql
)).ToHashSet(StringComparer.OrdinalIgnoreCase);


var updates = new Dictionary<string, StudentUpdate>(
    StringComparer.OrdinalIgnoreCase);

using var workbook = new XLWorkbook(
    @"E:\Courses\Simulation\Assignments\Assignment 16 - LINQ & Dapper\Mokhtar103-LINQ2-and-dapper\LmsLinq\student-updates.xlsx"
);
var worksheet = workbook.Worksheet("Students");

int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;

int rowsInFile = lastRow - 1;
int rejectedUnknown = 0;
int rejectedInvalidGpa = 0;
int rejectedMissingNumber = 0;
int validRows = 0;
for (int row = 2; row <= lastRow; row++)
{
    string studentNumber = worksheet.Cell(row, 1).GetString().Trim();

    if (string.IsNullOrWhiteSpace(studentNumber))
    {
        rejectedMissingNumber++;
        Console.WriteLine($"Row {row}: rejected - missing student number");
        continue;
    }

    if (!existingStudentNumbers.Contains(studentNumber))
    {
        rejectedUnknown++;
        Console.WriteLine($"Row {row}: rejected - unknown student");
        continue;
    }

    string gpaText = worksheet.Cell(row, 2).GetString().Trim();

    decimal? newGpa = null;

    if (!string.IsNullOrWhiteSpace(gpaText))
    {
        if (!decimal.TryParse(
                gpaText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal parsedGpa)
            || parsedGpa < 0
            || parsedGpa > 4)
        {
            rejectedInvalidGpa++;
            Console.WriteLine($"Row {row}: rejected - invalid GPA");
            continue;
        }

        newGpa = parsedGpa;
    }

    string phone = worksheet.Cell(row, 3).GetString().Trim();

    validRows++;
    updates[studentNumber] = new StudentUpdate
    {
        StudentNumber = studentNumber,
        CurrentGpa = newGpa,
        EmergencyContactPhone = string.IsNullOrWhiteSpace(phone)
            ? null
            : phone
    };
}

var updatesWithGpa = updates.Values
    .Where(x => x.CurrentGpa.HasValue)
    .Select(x => new StudentUpdateWithGpa
    {
        StudentNumber = x.StudentNumber,
        CurrentGpa = x.CurrentGpa!.Value,
        EmergencyContactPhone = x.EmergencyContactPhone
    })
    .ToList();

var updatesWithoutGpa = updates.Values
    .Where(x => !x.CurrentGpa.HasValue)
    .Select(x => new StudentUpdateWithoutGpa
    {
        StudentNumber = x.StudentNumber,
        EmergencyContactPhone = x.EmergencyContactPhone
    })
    .ToList();

await connection.OpenAsync();

using var transaction = connection.BeginTransaction();

int updatedWithGpa = 0;
int updatedWithoutGpa = 0;
try
{
    if (updatesWithGpa.Count > 0)
    {
        updatedWithGpa = await connection.BulkUpdateAsync(
            "[identity].StudentProfiles",
            updatesWithGpa,
            qualifiers: x => new { x.StudentNumber },
            transaction: transaction
        );
    }

    if (updatesWithoutGpa.Count > 0)
    {
        updatedWithoutGpa = await connection.BulkUpdateAsync(
            "identity.StudentProfiles",
            updatesWithoutGpa,
            qualifiers: x => new { x.StudentNumber },
            transaction: transaction
        );
    }

    transaction.Commit();

    Console.WriteLine($"Updated with GPA: {updatedWithGpa}");
    Console.WriteLine($"Updated without GPA: {updatedWithoutGpa}");
    Console.WriteLine($"Total updated: {updatedWithGpa + updatedWithoutGpa}");
}
catch
{
    transaction.Rollback();
    throw;
}
finally
{
    await connection.CloseAsync();
}

int rejected = rejectedUnknown
             + rejectedInvalidGpa
             + rejectedMissingNumber;

int duplicatesRemoved = validRows - updates.Count;

int sentToDatabase = updates.Count;

int updatedInDatabase = updatedWithGpa + updatedWithoutGpa;

Console.WriteLine();
Console.WriteLine("========== IMPORT REPORT ==========");

Console.WriteLine($"Rows in file:        {rowsInFile:N0}");

Console.WriteLine(
    $"Rejected:            {rejected:N0} " +
    $"({rejectedUnknown} unknown student number, " +
    $"{rejectedInvalidGpa} invalid GPA)");

Console.WriteLine($"Duplicates removed: {duplicatesRemoved:N0}");

Console.WriteLine($"Sent to database:    {sentToDatabase:N0}");

Console.WriteLine($"Updated in database: {updatedInDatabase:N0}");

Console.WriteLine("===================================");


public class StudentUpdate
{
    public string StudentNumber { get; set; } = null!;
    public decimal? CurrentGpa { get; set; }
    public string? EmergencyContactPhone { get; set; }
}

public class StudentUpdateWithGpa
{
    public string StudentNumber { get; set; } = null!;
    public decimal CurrentGpa { get; set; }
    public string? EmergencyContactPhone { get; set; }
}

public class StudentUpdateWithoutGpa
{
    public string StudentNumber { get; set; } = null!;
    public string? EmergencyContactPhone { get; set; }
}


#endregion