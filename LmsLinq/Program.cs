using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


#region Q01

//var aiCourses = db.CourseList
//                  .Where(c => c.Code.Contains("AI")
//                  && c.CreditHours >= 3
//                  && c.IsActive == true
//                  && c.Modules.Any(module => module.IsPublished == true))
//                  .OrderByDescending(c => c.CreditHours).ThenBy(c => c.Title)
//                  .Select(c => new
//                  {
//                      c.Code,
//                      c.Title,
//                      c.CreditHours,
//                      PublishedModules = c.Modules.Count(module => module.IsPublished == true),

//                  });

//foreach (var course in aiCourses)
//{
//    Console.WriteLine($"{course.Code} | {course.Title} | {course.CreditHours} | {course.PublishedModules}");
//}
#endregion

#region Q02

//var csInstructors = db.InstructorList
//                      .SelectMany(
//                      instructor => instructor.SectionAssignments,
//                      (instructor, sectionAssignments) => new
//                      {
//                          Instructor = instructor,
//                          Section = sectionAssignments.Section
//                      })
//                      .Where(course => course.Section.Course.Code.StartsWith("CS")
//                      && course.Section.Term.TermCode == "2026-SPRING")
//                      .GroupBy(ins => ins.Instructor)
//                      .Select(group => new
//                      {
//                          InstructorFirsName = group.Key.User.FirstName,
//                          InstructorLastName = group.Key.User.LastName,
//                          Title = group.Key.AcademicTitle,
//                          NumOfSections = group.Count(),
//                          NumOfDifferentCourses = group
//                                                .Select(x => x.Section.Course.Code)
//                                                .Distinct()
//                                                .Count()
//                      })
//                      .OrderByDescending(x => x.NumOfSections);

//foreach (var instructor in csInstructors)
//{
//    Console.WriteLine($"{instructor.InstructorFirsName} {instructor.InstructorLastName}" +
//        $" | {instructor.Title} | {instructor.NumOfSections} | {instructor.NumOfDifferentCourses}");
//}

#endregion

#region Q03

//var AverageScore = db.EnrollmentList
//                     .Where(enroll => enroll.FinalScore.HasValue)
//                     .GroupBy(enroll => new
//                     {
//                         TermCode = enroll.Section.Term.TermCode,
//                         Department = enroll.Section.Course.Department.Code
//                     })
//                     .Where(group => group.Count() > 50)
//                     .Select(group => new
//                     {
//                         TermCode = group.Key.TermCode,
//                         Department = group.Key.Department,
//                         Graded = group.Count(),
//                         AverageScore = group.Average(group => group.FinalScore)
//                     })
//                     .OrderBy(result => result.TermCode).ThenByDescending(result => result.AverageScore);

//foreach (var item in AverageScore)
//{
//    Console.WriteLine($"{item.TermCode} | {item.Department} | {item.Graded} | {item.AverageScore:F2}");
//}
#endregion

#region Q04

//var owedPerStudent = db.InvoiceList.AggregateBy(
//    keySelector: invoice => (
//     StudentNumber: invoice.Student.StudentNumber,
//     FirstName: invoice.Student.User.FirstName,
//     LastName: invoice.Student.User.LastName
//    ),
//    seed: (TotalOwed: 0m, InvoiceCount: 0),
//    func: (total, invoice) => (
//    TotalOwed: total.TotalOwed + invoice.TotalAmount - invoice.PaidAmount,
//    InvoiceCount: total.InvoiceCount + 1
//    ))
//    .Where(student => student.Value.TotalOwed > 15000m)
//    .OrderByDescending(student => student.Value.TotalOwed)
//    .Select(student => new
//    {
//        StudentNumber = student.Key.StudentNumber,
//        NumOfInvoices = student.Value.InvoiceCount,
//        Owed = student.Value.TotalOwed,
//        FirstName = student.Key.FirstName,
//        LastName = student.Key.LastName,
//    });

//foreach(var student in owedPerStudent)
//{
//    Console.WriteLine($"{student.StudentNumber} | {student.FirstName} {student.LastName}" +
//        $" | {student.NumOfInvoices} | {student.Owed:N2}");
//}


#endregion

#region Q05

//var termInvoices = db.AcademicTermList
//                     .LeftJoin(
//                     db.InvoiceList,
//                     term => term.Id,
//                     invoice => invoice.TermId,
//                     (term, invoice) => new
//                     {
//                         Term = term,
//                         Invoice = invoice
//                     })
//                     .GroupBy(x => x.Term)
//                     .Select(group => new
//                     {
//                         Code = group.Key.TermCode,
//                         Invoices = group.Count(x => x.Invoice != null),
//                         Billed = group.Sum(x => x.Invoice != null
//                            ? x.Invoice.TotalAmount : 0m),
//                         Collected = group.Sum(x => x.Invoice != null
//                             ? x.Invoice.PaidAmount : 0m)
//                     })
//                     .OrderBy(result => result.Code);

//foreach (var term in termInvoices)
//{
//    Console.WriteLine($"{term.Code} | {term.Invoices} | {term.Billed:N2} | {term.Collected:N2}");
//}
#endregion

#region Q06

//var retakenCourses = db.EnrollmentList
//                    .Where(failed =>
//                        failed.FinalScore.HasValue &&
//                        failed.FinalScore.Value < failed.Section.Course.PassingScore)
//                    .SelectMany(
//                        failed => failed.Student.Enrollments,
//                        (failed, other) => new
//                        {
//                            Failed = failed,
//                            Passed = other
//                        })
//                    .Where(x =>
//                        x.Passed.Section.Course.Code == x.Failed.Section.Course.Code &&
//                        x.Passed.FinalScore.HasValue &&
//                        x.Passed.FinalScore.Value >= x.Passed.Section.Course.PassingScore &&
//                        string.Compare(
//                            x.Passed.Section.Term.TermCode,
//                            x.Failed.Section.Term.TermCode) > 0)
//                    .Select(x => new
//                    {
//                        StudentNumber = x.Failed.Student.StudentNumber,
//                        CourseCode = x.Failed.Section.Course.Code,
//                        FailedIn = x.Failed.Section.Term.TermCode,
//                        PassedIn = x.Passed.Section.Term.TermCode,
//                        PassingScore = x.Passed.FinalScore
//                    });

//foreach (var course in retakenCourses)
//{
//    Console.WriteLine($"{course.StudentNumber} {course.CourseCode} {course.FailedIn} {course.PassedIn} {course.PassingScore}");
//}


#endregion

#region Q07

//var requiredCourses = db.StudentList
//                        .Where(student => student.StudentNumber == "S202000001")
//                        .SelectMany(student => student.Memberships)
//                        .Where(membership => membership.IsActive == true)
//                        .SelectMany(membership => membership.Program.ProgramCourses)
//                        .Where(pc => pc.IsRequired == true)
//                        .Select(pc => new
//                        {
//                            CourseId = pc.Course.Id,
//                            RecTerm = pc.RecommendedTerm,
//                            CourseCode = pc.Course.Code,
//                            CourseTitle = pc.Course.Title,

//                        });

//var completedCourses = db.StudentList
//                        .Where(student => student.StudentNumber == "S202000001")
//                        .SelectMany(student => student.Enrollments)
//                        .Where(enrollment =>
//                            enrollment.FinalScore.HasValue &&
//                            enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)
//                        .Select(enrollment => enrollment.Section.Course.Id);


//var remainingCourses = requiredCourses
//                        .ExceptBy(completedCourses, course => course.CourseId)
//                        .OrderBy(course => course.RecTerm)
//                        .ThenBy(course => course.CourseCode)
//                        .Select(course => new
//                        {
//                            RecommendedTerm = course.RecTerm,
//                            CourseCode = course.CourseCode,
//                            CourseTitle = course.CourseTitle
//                        });

//foreach (var course in remainingCourses)
//{
//    Console.WriteLine($"{course.RecommendedTerm} | {course.CourseCode} | {course.CourseTitle}");
//}

#endregion

#region Q08

//var busiestSection = db.SectionList
//                       .Where(section => section.Term.TermCode == "2026-SPRING")
//                       .OrderByDescending(section => section.Enrollments.Count(enroll => enroll.EnrollmentStatus.Code == "ENROLLED"))
//                       .FirstOrDefault();

//var instructors = busiestSection?.Instructors
//                     .Select(ins => new
//                     {
//                         Email = ins.Instructor.User.Email,
//                         Role = "Instructor"
//                     });

//var students = busiestSection?.Enrollments
//                              .Where(enroll => enroll.EnrollmentStatus.Code == "ENROLLED")
//                              .Select(enroll => new
//                              {
//                                  Email = enroll.Student.User.Email,
//                                  Role = "Student"
//                              });

//var recipients = instructors?
//                    .UnionBy(students!, person => person.Email)
//                    .Select(rec => new
//                    {
//                        SectionCode = busiestSection?.SectionCode,
//                        rec.Email,
//                        rec.Role,
//                    });


//if (recipients is not null)
//{
//    foreach (var recipient in recipients)
//    {
//        Console.WriteLine($"{recipient.SectionCode} {recipient.Role} {recipient.Email}");
//    }
//}

#endregion

#region Q09

//var passedLookup = db.EnrollmentList
//    .Where(enroll => enroll.FinalScore.HasValue)
//    .Select(enroll => new
//    {
//        StudentNumber = enroll.Student.StudentNumber,
//        CourseId = enroll.Section.Course.Id,
//        FinalScore = enroll.FinalScore!.Value
//    })
//    .ToList()
//    .ToLookup(
//        enroll => (enroll.StudentNumber, enroll.CourseId),
//        enroll => enroll.FinalScore
//    );

//var csEnrollments = db.EnrollmentList
//    .Where(enroll =>
//        enroll.Section.Term.TermCode == "2026-SPRING" &&
//        enroll.EnrollmentStatus.Code == "ENROLLED" &&
//        enroll.Section.Course.Code.StartsWith("CS"))
//    .Select(enroll => new
//    {
//        StudentNumber = enroll.Student.StudentNumber,
//        Course = enroll.Section.Course
//    })
//    .ToList();

//var missingPrerequisites = csEnrollments
//    .SelectMany(
//        enroll => enroll.Course.Prerequisites,
//        (enroll, prerequisite) => new
//        {
//            enroll.StudentNumber,
//            EnrolledCourse = enroll.Course.Code,
//            Prerequisite = prerequisite
//        })
//    .Where(x =>
//        !passedLookup[
//            (x.StudentNumber, x.Prerequisite.PrerequisiteCourseId)
//        ].Any(score => score >= x.Prerequisite.MinimumGradePercent))
//    .Select(x => new
//    {
//        StudentNumber = x.StudentNumber,
//        EnrolledCourse = x.EnrolledCourse,
//        MissingPrerequisite = x.Prerequisite.PrerequisiteCourse.Code,
//        MinimumGrade = x.Prerequisite.MinimumGradePercent
//    })
//    .OrderBy(x => x.EnrolledCourse);

//foreach (var preq in missingPrerequisites)
//{
//    Console.WriteLine($"{preq.StudentNumber} | {preq.EnrolledCourse} | {preq.MissingPrerequisite} | {preq.MinimumGrade}");
//}


#endregion

#region Q10

//var overSections = db.SectionList
//    .Where(section => section.Term.TermCode == "2026-SPRING")
//    .ToDictionary(
//    section => section.Id,
//    section => new
//    {
//        SectionCode = section.SectionCode,
//        CourseCode = section.Course.Code,
//        Capacity = section.Capacity,
//        EnrolledCount = section.Enrollments.Count(enroll => enroll.EnrollmentStatus.CountsTowardCapacity)
//    })
//    .Where(result => result.Value.EnrolledCount > result.Value.Capacity)
//    .OrderByDescending(result => result.Value.EnrolledCount - result.Value.Capacity)
//    .Select(result => new
//     {
//         Section = result.Value.SectionCode,
//         CourseCode = result.Value.CourseCode,
//         Capacity = result.Value.Capacity,
//         Enrolled = result.Value.EnrolledCount,
//         OverBy = result.Value.EnrolledCount - result.Value.Capacity
//     });

//foreach (var section in overSections)
//{
//    Console.WriteLine($"{section.Section} | {section.CourseCode} | {section.Capacity} | {section.Enrolled} | {section.OverBy}");
//}
#endregion

#region Q11

//var gradedStudents = db.EnrollmentList
//                       .Where(enroll => enroll.Section.Term.TermCode == "2025-SPRING"
//                       && enroll.Section.Course.Department.Code == "CS"
//                       && enroll.FinalGrade is not null)
//                       .Select(enroll => enroll.FinalGrade!)
//                       .CountBy(grade => grade);

//var distrubtions = gradedStudents
//    .Select(grade => new
//    {
//        Grade = grade.Key,
//        NumOfStudents = grade.Value,
//        Percent = grade.Value * 100.0 / gradedStudents.Sum(g => g.Value)
//    })
//    .OrderBy(grade => grade.Grade);

//foreach (var result in distrubtions)
//{
//    Console.WriteLine($"{result.Grade} | {result.NumOfStudents} | {result.Percent:F1}%");
//}
#endregion

#region Q12

//var studentPath = db.ProgramList
//                    .Where(p => p.IsActive == true)
//                    .OrderBy(p => p.Code)
//                    .Select(p => new
//                    {
//                        ProgramCode = p.Code,
//                        StudyPath = p.ProgramCourses
//                                     .Where(pc => pc.IsRequired == true)
//                                     .OrderBy(pc => pc.Course.Code)
//                                     .Take(5)
//                                     .Select(pc => pc.Course.Code)
//                                     .Aggregate((joined, course) => joined + " -> " + course)
//                    });

//foreach (var path in studentPath)
//{
//    Console.WriteLine($"{path.ProgramCode} | {path.StudyPath}");
//}

#endregion

#region Q13

//var sections = db.SectionList
//                 .Where(section => section.Course.Code.StartsWith("CS")
//                 && section.Term.TermCode == "2026-SPRING")
//                 .GroupBy(section => section.Course)
//                 .Where(group => group.Count() > 1)
//                 .Select(group => new
//                 {
//                     CourseCode = group.Key.Code,

//                     BusiestSection = group.MaxBy(section => section.Enrollments.Count()),

//                     QuietestSection = group.MinBy(section => section.Enrollments.Count())

//                 })
//                 .Select(result => new
//                 {
//                     result.CourseCode,

//                     BusiestSection = result?.BusiestSection?.SectionCode,
//                     BusiestSectionCount = result?.BusiestSection?.Enrollments.Count(),

//                     QuietestSection = result?.QuietestSection?.SectionCode,
//                     QuietestSectionCount = result?.QuietestSection?.Enrollments.Count()

//                 });

//foreach (var section in sections)
//{
//    Console.WriteLine($"{section.CourseCode} | {section.BusiestSection} | {section.BusiestSectionCount} | " +
//        $"{section.QuietestSection} | {section.QuietestSectionCount}");
//}
#endregion

#region Q14

//var examSeating = db.EnrollmentList
//                    .Where(enroll => enroll.Section.Course.Code == "CS101"
//                    && enroll.Section.Term.TermCode == "2026-SPRING"
//                    && enroll.EnrollmentStatus.Code == "ENROLLED")
//                    .Select(enroll => new
//                    {
//                        FirstName = enroll.Student.User.FirstName,
//                        LastName = enroll.Student.User.LastName,
//                        StudentNumber = enroll.Student.StudentNumber
//                    })
//                    .OrderBy(result => result.LastName)
//                    .ThenBy(result  => result.FirstName)
//                    .Chunk(40)
//                    .Select((hall, index) => new
//                    {
//                        Hall = index + 1,
//                        SeatsUsed = hall.Length,
//                        FirstStudent = hall.First(),
//                        LastStudent = hall.Last()
//                    });

//foreach (var chunk in examSeating)
//{
//    Console.WriteLine($"Hall {chunk.Hall} | {chunk.SeatsUsed} | {chunk.FirstStudent.StudentNumber} | {chunk.LastStudent.StudentNumber}");
//}
#endregion

#region Q15

//int pageSize = 10, pageNum = 3;

//var leaderboard = db.StudentList
//                    .OrderByDescending(s => s.CurrentGpa).ThenBy(s => s.StudentNumber)
//                     .Skip((pageNum - 1) * pageSize)
//                     .Take(pageSize)
//                     .Select(s => new
//                     {
//                         s.StudentNumber,
//                         FirstName = s.User.FirstName,
//                         LastName = s.User.LastName,
//                         Gpa = s.CurrentGpa
//                     });

//foreach (var (index, item) in leaderboard.Index())
//{
//    Console.WriteLine($" {(pageNum - 1) * pageSize + index + 1} | {item.StudentNumber} | {item.FirstName} {item.LastName} | {item.Gpa}");
//}

//var leaderboard2 = db.StudentList
//    .OrderByDescending(s => s.CurrentGpa)
//    .ThenBy(s => s.StudentNumber)
//    .ToList();

//Console.WriteLine("\n======================= Rank 100 =======================\n");
//var rank100 = leaderboard2.ElementAtOrDefault(99);

//if (rank100 != null)
//{
//    Console.WriteLine(
//        $"100 | {rank100.StudentNumber} | {rank100.User.FirstName} {rank100.User.LastName} | {rank100.CurrentGpa}");
//}

#endregion

#region Q16

//var mostGradedCourse = db.EnrollmentList
//                         .Where(enroll => enroll.FinalScore.HasValue)
//                         .GroupBy(enroll => enroll.Section.Course)
//                         .OrderByDescending(group => group.Count())
//                         .Select(group => new
//                         {
//                             Course = group.Key,
//                             GradedCount = group.Count(),
//                         })
//                         .FirstOrDefault();

//var termAverages = db.EnrollmentList
//                     .Where(enroll => enroll.Section.Course.Id == mostGradedCourse?.Course.Id
//                     && enroll.FinalScore.HasValue)
//                     .GroupBy(enroll => enroll.Section.Term)
//                     .Select(group => new
//                     {
//                         TermCode = group.Key.TermCode,
//                         AverageScore = group.Average(enroll => enroll.FinalScore),
//                         TermDate = group.Key.StartDate,

//                     })
//                     .OrderBy(result => result.TermDate)
//                     .TakeLast(5);

//var result = termAverages
//    .Zip(
//        termAverages.Skip(1),
//        (previous, current) => new
//        {
//            CourseCode = mostGradedCourse?.Course.Code,
//            Term = current.TermCode,
//            AverageScore = current.AverageScore,
//            Change = current.AverageScore - previous.AverageScore
//        });

//foreach(var item in result)
//{
//    Console.WriteLine(
//        $"{item.CourseCode} | {item.Term} | {item.AverageScore:F2} | {item.Change:+0.00;-0.00;0.00}");
//}
#endregion

#region Q17

//var walletStudents = db.PaymentMethodList
//                       .Where(method => method.Code == "WALLET")
//                       .SelectMany(method => method.Payments)
//                       .Select(payment => payment.Invoice.Student.StudentNumber)
//                       .ToHashSet();

//var result = db.InvoiceList
//               .Where(invoice => walletStudents.Contains(invoice.Student.StudentNumber)
//               && invoice.TotalAmount > invoice.PaidAmount)
//               .GroupBy(invoice => invoice.Student)
//               .Select(group => new
//               {
//                   StudentNumber = group.Key.StudentNumber,
//                   FirstName = group.Key.User.FirstName,
//                   LastName = group.Key.User.LastName,
//                   OpenInvoices = group.Count(),
//                   RemainingAmount = group.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
//               })
//               .OrderByDescending(result => result.RemainingAmount);

//foreach (var student in result)
//{
//    Console.WriteLine($"{student.StudentNumber} | {student.FirstName} {student.LastName}" +
//        $" | {student.OpenInvoices}" +
//        $" | {student.RemainingAmount:N2}");
//}

#endregion

#region Q18


//var riskStudentsEnrollments = db.EnrollmentList
//    .OrderByDescending(enroll => enroll.EnrolledAtUtc)
//    .DistinctBy(enroll => enroll.Student.StudentNumber)
//    .Where(enroll =>
//        enroll.EnrollmentStatus.Code == "DROPPED" ||
//        enroll.EnrollmentStatus.Code == "WITHDRAWN")
//    .OrderBy(enroll => enroll.Student.StudentNumber)
//    .Select(enroll => new
//    {
//        StudentNumber = enroll.Student.StudentNumber,
//        CourseCode = enroll.Section.Course.Code,
//        Status = enroll.EnrollmentStatus.Code,
//        EnrolledOn = enroll.EnrolledAtUtc
//    });

//foreach (var enroll in riskStudentsEnrollments)
//{
//    Console.WriteLine($"{enroll.StudentNumber} | {enroll.CourseCode} | {enroll.Status} | {enroll.EnrolledOn:yyyy-MM-d}");
//}

#endregion

#region Q19

//var hardestQuestions = db.AttemptAnswerList
//                         .Where(answer => answer.Question.QuestionType == 1)
//                         .GroupBy(answer => answer.Question)
//                         .Where(group => group.Count() >= 50)
//                         .Select(group => new
//                         {
//                             QuestionId = group.Key.Id,
//                             Prompt = group.Key.Prompt,
//                             Answers = group.Count(),
//                             CorrectPercent = group.Count(answer => answer.SelectedChoice!.IsCorrect) * 100.0
//                                               / group.Count(),

//                         })
//                         .OrderBy(question => question.CorrectPercent)
//                         .Take(10)
//                         .Select(question => new
//                            {
//                                question.QuestionId,
//                                Prompt = question.Prompt.Length > 30
//                                    ? question.Prompt.Substring(0, 30)
//                                    : question.Prompt,
//                                question.Answers,
//                                question.CorrectPercent
//                            });

//foreach (var question in hardestQuestions)
//{
//    Console.WriteLine($"{question.QuestionId} | {question.Prompt}... | {question.Answers} | {question.CorrectPercent:N1}%");
//}

#endregion

#region Q20

var passedStudents = db.StudentList
    .SelectMany(
        student => student.Memberships
            .Where(m => m.IsActive),
        (student, membership) => new
        {
            Student = student,
            Program = membership.Program
        })
    .Where(x => x.Program.ProgramCourses
        .Where(pc => pc.RecommendedTerm == 1)
        .All(pc => x.Student.Enrollments.Any(enroll =>
            enroll.Section.Course.Id == pc.Course.Id &&
            enroll.FinalScore.HasValue &&
            enroll.FinalScore.Value >= pc.Course.PassingScore)))
    .Select(x => new
    {
        ProgramCode = x.Program.Code,
        StudentNumber = x.Student.StudentNumber,
        StudentName = x.Student.User.FirstName + " " +
                      x.Student.User.LastName,
        FirstTermCourses = x.Program.ProgramCourses
            .Where(pc => pc.RecommendedTerm == 1)
            .Select(pc => pc.Course.Code)
            .Count()
    })
    .OrderBy(result => result.ProgramCode);

foreach (var student in passedStudents)
{
    Console.WriteLine($"{student.ProgramCode} | {student.StudentNumber} | {student.StudentName} | {student.FirstTermCourses}");
}
#endregion