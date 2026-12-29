namespace StudentManagementSystem
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }

        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Courses = new List<Course>();
        }

        public bool Enroll(Course course)
        {
            if (course == null || Courses.Any(c => c.CourseId == course.CourseId))
                return false;

            Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string courseNames = Courses.Count == 0
                ? "No courses enrolled"
                : string.Join(", ", Courses.Select(c => c.Title));

            return $"Student ID: {StudentId}\nName: {Name}\nAge: {Age}\nCourses: {courseNames}";
        }
    }

    public class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;
        }

        public string PrintDetails()
        {
            return $"Instructor ID: {InstructorId}\nName: {Name}\nSpecialization: {Specialization}";
        }
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;
            Title = title;
            Instructor = instructor;
        }

        public string PrintDetails()
        {
            string instructorName = Instructor == null ? "Not assigned" : Instructor.Name;
            return $"Course ID: {CourseId}\nTitle: {Title}\nInstructor: {instructorName}";
        }
    }

    public class StudentManager
    {
        public List<Student> Students { get; private set; }
        public List<Course> Courses { get; private set; }
        public List<Instructor> Instructors { get; private set; }

        public StudentManager()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<Instructor>();
        }

        public bool AddStudent(Student student)
        {
            if (student == null || FindStudent(student.StudentId) != null)
                return false;

            Students.Add(student);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (course == null || FindCourse(course.CourseId) != null)
                return false;

            if (course.Instructor == null ||
                FindInstructor(course.Instructor.InstructorId) == null)
                return false;

            Courses.Add(course);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null || FindInstructor(instructor.InstructorId) != null)
                return false;

            Instructors.Add(instructor);
            return true;
        }

        public Student FindStudent(int studentId)
        {
            return Students.FirstOrDefault(s => s.StudentId == studentId);
        }

        public Student FindStudent(string name)
        {
            return Students.FirstOrDefault(s =>
                s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public Course FindCourse(int courseId)
        {
            return Courses.FirstOrDefault(c => c.CourseId == courseId);
        }

        public Course FindCourse(string title)
        {
            return Courses.FirstOrDefault(c =>
                c.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public Instructor FindInstructor(int instructorId)
        {
            return Instructors.FirstOrDefault(i => i.InstructorId == instructorId);
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student == null || course == null)
                return false;

            return student.Enroll(course);
        }

        public bool UpdateStudent(int studentId, string newName, int newAge)
        {
            Student student = FindStudent(studentId);

            if (student == null || string.IsNullOrWhiteSpace(newName) || newAge <= 0)
                return false;

            student.Name = newName;
            student.Age = newAge;
            return true;
        }

        public bool DeleteStudent(int studentId)
        {
            Student student = FindStudent(studentId);

            if (student == null)
                return false;

            Students.Remove(student);
            return true;
        }

        public bool IsStudentEnrolled(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);

            return student != null &&
                   student.Courses.Any(c => c.CourseId == courseId);
        }

        public string GetInstructorNameByCourseName(string courseName)
        {
            Course course = FindCourse(courseName);

            if (course == null)
                return "Course not found";

            return course.Instructor == null
                ? "No instructor assigned"
                : course.Instructor.Name;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========== Student Management System ==========");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID or Name");
                Console.WriteLine("9. Find Course by ID or Name");
                Console.WriteLine("10. Update Student Information");
                Console.WriteLine("11. Delete Student");
                Console.WriteLine("12. Check Student Enrollment (Bonus)");
                Console.WriteLine("13. Get Instructor by Course Name (Bonus)");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddStudent(manager);
                        break;
                    case 2:
                        AddInstructor(manager);
                        break;
                    case 3:
                        AddCourse(manager);
                        break;
                    case 4:
                        EnrollStudent(manager);
                        break;
                    case 5:
                        ShowStudents(manager);
                        break;
                    case 6:
                        ShowCourses(manager);
                        break;
                    case 7:
                        ShowInstructors(manager);
                        break;
                    case 8:
                        SearchStudent(manager);
                        break;
                    case 9:
                        SearchCourse(manager);
                        break;
                    case 10:
                        UpdateStudent(manager);
                        break;
                    case 11:
                        DeleteStudent(manager);
                        break;
                    case 12:
                        CheckEnrollment(manager);
                        break;
                    case 13:
                        ShowInstructorByCourse(manager);
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        static int ReadInt(string message)
        {
            int value;
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Invalid number. Try again: ");

            return value;
        }

        static string ReadText(string message)
        {
            Console.Write(message);
            string value = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(value))
            {
                Console.Write("Value cannot be empty. Try again: ");
                value = Console.ReadLine();
            }

            return value.Trim();
        }

        static void AddStudent(StudentManager manager)
        {
            int id = ReadInt("Enter student ID: ");
            string name = ReadText("Enter student name: ");
            int age = ReadInt("Enter student age: ");

            if (age <= 0)
            {
                Console.WriteLine("Age must be greater than zero.");
                return;
            }

            Student student = new Student(id, name, age);

            Console.WriteLine(manager.AddStudent(student)
                ? "Student added successfully."
                : "Could not add student. The ID may already exist.");
        }

        static void AddInstructor(StudentManager manager)
        {
            int id = ReadInt("Enter instructor ID: ");
            string name = ReadText("Enter instructor name: ");
            string specialization = ReadText("Enter specialization: ");

            Instructor instructor = new Instructor(id, name, specialization);

            Console.WriteLine(manager.AddInstructor(instructor)
                ? "Instructor added successfully."
                : "Could not add instructor. The ID may already exist.");
        }

        static void AddCourse(StudentManager manager)
        {
            int id = ReadInt("Enter course ID: ");
            string title = ReadText("Enter course title: ");

            if (manager.Courses.Any(c => c.CourseId == id))
            {
                Console.WriteLine("A course with this ID already exists.");
                return;
            }

            if (manager.Instructors.Count == 0)
            {
                Console.WriteLine("Add an instructor before adding a course.");
                return;
            }

            ShowInstructors(manager);
            int instructorId = ReadInt("Enter instructor ID for this course: ");
            Instructor instructor = manager.FindInstructor(instructorId);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                return;
            }

            Course course = new Course(id, title, instructor);

            Console.WriteLine(manager.AddCourse(course)
                ? "Course added successfully."
                : "Could not add course.");
        }

        static void EnrollStudent(StudentManager manager)
        {
            int studentId = ReadInt("Enter student ID: ");
            int courseId = ReadInt("Enter course ID: ");

            Console.WriteLine(manager.EnrollStudentInCourse(studentId, courseId)
                ? "Student enrolled successfully."
                : "Enrollment failed. Check the IDs or whether the student is already enrolled.");
        }

        static void ShowStudents(StudentManager manager)
        {
            if (manager.Students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (Student student in manager.Students)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine(student.PrintDetails());
            }
        }

        static void ShowCourses(StudentManager manager)
        {
            if (manager.Courses.Count == 0)
            {
                Console.WriteLine("No courses found.");
                return;
            }

            foreach (Course course in manager.Courses)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine(course.PrintDetails());
            }
        }

        static void ShowInstructors(StudentManager manager)
        {
            if (manager.Instructors.Count == 0)
            {
                Console.WriteLine("No instructors found.");
                return;
            }

            foreach (Instructor instructor in manager.Instructors)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine(instructor.PrintDetails());
            }
        }

        static void SearchStudent(StudentManager manager)
        {
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Name");
            int choice = ReadInt("Choose search type: ");

            Student student = null;

            if (choice == 1)
                student = manager.FindStudent(ReadInt("Enter student ID: "));
            else if (choice == 2)
                student = manager.FindStudent(ReadText("Enter student name: "));
            else
            {
                Console.WriteLine("Invalid search type.");
                return;
            }

            Console.WriteLine(student == null
                ? "Student not found."
                : student.PrintDetails());
        }

        static void SearchCourse(StudentManager manager)
        {
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Title");
            int choice = ReadInt("Choose search type: ");

            Course course = null;

            if (choice == 1)
                course = manager.FindCourse(ReadInt("Enter course ID: "));
            else if (choice == 2)
                course = manager.FindCourse(ReadText("Enter course title: "));
            else
            {
                Console.WriteLine("Invalid search type.");
                return;
            }

            Console.WriteLine(course == null
                ? "Course not found."
                : course.PrintDetails());
        }

        static void UpdateStudent(StudentManager manager)
        {
            int id = ReadInt("Enter student ID to update: ");

            if (manager.FindStudent(id) == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            string newName = ReadText("Enter new name: ");
            int newAge = ReadInt("Enter new age: ");

            Console.WriteLine(manager.UpdateStudent(id, newName, newAge)
                ? "Student information updated successfully."
                : "Update failed. Check the entered information.");
        }

        static void DeleteStudent(StudentManager manager)
        {
            int id = ReadInt("Enter student ID to delete: ");

            Console.WriteLine(manager.DeleteStudent(id)
                ? "Student deleted successfully."
                : "Student not found.");
        }

        static void CheckEnrollment(StudentManager manager)
        {
            int studentId = ReadInt("Enter student ID: ");
            int courseId = ReadInt("Enter course ID: ");

            Console.WriteLine(manager.IsStudentEnrolled(studentId, courseId)
                ? "Yes, the student is enrolled in this course."
                : "No, the student is not enrolled (or one of the IDs is invalid).");
        }

        static void ShowInstructorByCourse(StudentManager manager)
        {
            string courseName = ReadText("Enter course name: ");
            Console.WriteLine("Instructor: " +
                manager.GetInstructorNameByCourseName(courseName));
        }
    }
}
