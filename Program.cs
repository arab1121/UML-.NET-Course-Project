using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Dynamic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace UML_PROJECT
{
    [Serializable]
    class Server
    {
        public Server() { }
        //Return Function
        public static List<Student> ReturnStudentList()
        {
            FileStream fileStream = new FileStream("student.txt", FileMode.OpenOrCreate);
            BinaryFormatter formatter = new BinaryFormatter();
            List<Student> list = new List<Student>();
            while (fileStream.Position < fileStream.Length)
            {
                list.Add((Student)formatter.Deserialize(fileStream));
            }
            fileStream.Close();
            return list;
        }
        public static List<Teatcher> ReturnTeatcherList()
        {

            FileStream fileStream1 = new FileStream("teatcher.txt", FileMode.OpenOrCreate);
            BinaryFormatter formatter1 = new BinaryFormatter();
            List<Teatcher> list = new List<Teatcher>();
            while (fileStream1.Position < fileStream1.Length)
            {
                list.Add((Teatcher)formatter1.Deserialize(fileStream1));
            }
            fileStream1.Close();
            return list;
        }
        public static List<Course> ReturnCourseList()
        {

            FileStream fileStream1 = new FileStream("cource.txt", FileMode.OpenOrCreate);
            BinaryFormatter formatter1 = new BinaryFormatter();
            List<Course> list = new List<Course>();
            while (fileStream1.Position < fileStream1.Length)
            {
                list.Add((Course)formatter1.Deserialize(fileStream1));
            }
            fileStream1.Close();
            return list;
        }
        public static List<Massage> ReturnMassageList()
        {

            FileStream fileStream1 = new FileStream("massage.txt", FileMode.OpenOrCreate);
            BinaryFormatter formatter1 = new BinaryFormatter();
            List<Massage> list = new List<Massage>();
            while (fileStream1.Position < fileStream1.Length)
            {
                list.Add((Massage)formatter1.Deserialize(fileStream1));
            }
            fileStream1.Close();
            return list;
        }
        public static List<Grade> ReturnGradeList()
        {

            FileStream fileStream1 = new FileStream("grade.txt", FileMode.OpenOrCreate);
            BinaryFormatter formatter1 = new BinaryFormatter();
            List<Grade> list = new List<Grade>();
            while (fileStream1.Position < fileStream1.Length)
            {
                list.Add((Grade)formatter1.Deserialize(fileStream1));
            }
            fileStream1.Close();
            return list;
        }
        //Store One Data
        public static void StoreServer(Teatcher teatcher)
        {
            FileStream fileStream = new FileStream("teatcher.txt", FileMode.Append);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fileStream, teatcher);
            fileStream.Close();
        }
        public static void StoreServer(Student student)
        {
            FileStream fileStream = new FileStream("student.txt", FileMode.Append);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(fileStream, student);
            fileStream.Close();
        }
        public static void StoreServer(Course student)
        {
            FileStream fileStream = new FileStream("cource.txt", FileMode.Append);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(fileStream, student);
            fileStream.Close();
        }
        public static void StoreServer(Grade student)
        {
            FileStream fileStream = new FileStream("grade.txt", FileMode.Append);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(fileStream, student);
            fileStream.Close();
        }
        public static void StoreServer(Massage student)
        {
            FileStream fileStream = new FileStream("massage.txt", FileMode.Append);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(fileStream, student);
            fileStream.Close();
        }
        //Store New List
        public static void StoreNewData(List<Teatcher> msList) 
        {
            FileStream fileStream = new FileStream("teatcher.txt", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            for (int i = 0; i < msList.Count; i++)
            {
                bf.Serialize(fileStream, msList[i]);
            }
            fileStream.Close();

        }
        public static void StoreNewData(List<Student> msList)
        {
            FileStream fileStream = new FileStream("student.txt", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            for (int i = 0; i < msList.Count; i++)
            {
                bf.Serialize(fileStream, msList[i]);
            }
            fileStream.Close();

        }
        public static void StoreNewData(List<Course> msList)
        {
            FileStream fileStream = new FileStream("cource.txt", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            for (int i = 0; i < msList.Count; i++)
            {
                bf.Serialize(fileStream, msList[i]);
            }
            fileStream.Close();

        }
        public static void StoreNewData(List<Massage> msList)
        {
            FileStream fileStream = new FileStream("massage.txt", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            for (int i = 0; i < msList.Count; i++)
            {
                bf.Serialize(fileStream, msList[i]);
            }
            fileStream.Close();

        }
        public static void StoreNewData(List<Grade> msList)
        {
            FileStream fileStream = new FileStream("grade.txt", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            for (int i = 0; i < msList.Count; i++)
            {
                bf.Serialize(fileStream, msList[i]);
            }
            fileStream.Close();

        }
        //Display Function
        public static void Disply_All_Student()
        {
            if (File.Exists("student.txt"))
            {

                List<Student> stList = new List<Student>();
                stList = Server.ReturnStudentList();
                foreach (Student st in stList)
                {
                    st.print_for_admin();
                }
            }
        }
        public static void Disply_All_Teatcher()
        {
            if (File.Exists("teatcher.txt"))
            {
                List<Teatcher> stList = new List<Teatcher>();
                stList = Server.ReturnTeatcherList();
                foreach (Teatcher st in stList)
                {
                    st.print_for_admin();
                }
            }
        }
        public static void Disply_All_Student_Name()
        {
            if (File.Exists("student.txt"))
            {
                List<Student> stList = new List<Student>();
                stList = Server.ReturnStudentList();
                int i = 1;
                foreach (Student st in stList)
                {
                    Console.Write(i++);
                    st.print_for_studentname();
                }
            }
        }
        public static void Disply_All_Teatcher_Withoutpass()
        {

            List<Teatcher> stList = new List<Teatcher>();
            stList = Server.ReturnTeatcherList();
            foreach (Teatcher st in stList)
            {
                st.print_for_admin_withoutpass();
            }
        }
        public static void Display_All_Course() 
        {
            FileStream fileStream = new FileStream("cource.txt", FileMode.OpenOrCreate);
            BinaryFormatter bf = new BinaryFormatter();
            List<Course> list = new List<Course>();
            while (fileStream.Position < fileStream.Length)
            {
                list.Add((Course)bf.Deserialize(fileStream));
            }
            fileStream.Close();
            foreach (Course course in list)
            {
                course.print_for_admincource();

            }
        }
        public static void Veiw_Student_Account_mode(bool action) 
        {
            List<Student> msList = new List<Student>();
            msList = Server.ReturnStudentList();
            Console.WriteLine("This all course can be action {0}", action);
            for (int i = 0; i < msList.Count; i++)
            {
                if (action != msList[i].Enable)
                {
                    msList[i].print_for_studentname();
                }
            }
        }
        public static void PrintAllCourseStudy(string student)
        {
            List<Course> courses = new List<Course>();
            List<Course> courses1 = new List<Course>();
            courses1 = Server.ReturnCourseList();
            courses = Server.ReturnCourseList();
            for (int i = 0; i < courses.Count; i++)
            {
                for (int j = 0; j < courses[i].Stdlist.Count; j++)
                {
                    if (student == courses[i].Stdlist[j].UserName)
                    {
                        courses[i].print_for_coursename();
                    }
                }
            }

        }
        public static void Display_Courseid_teatched(Teatcher teatcher)

        {
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            for (int i = 0; i < courses.Count; i++)
            {
                if (teatcher.UserName == courses[i].Name_teatcher)
                {
                    courses[i].print_for_coursename();
                }
            }
        }
        public static void Display_Grade_Specific_Student(string studentname) 
        {
        
        }
        public static bool Chick_if_course_found(string courseid)
        {
            List<Course> course = new List<Course>();
            course = Server.ReturnCourseList();
            for (int i = 0; i<course.Count; i++)
            {
                if (course[i].Id == courseid) 
                { return true; }
            }
            return false;
        }
        //End Server Function
    }
    //End class Server
    //User class begin
    [Serializable]
    class User
    {
        private string name;
        private string password;
        public string UserName
        {
            get { return name; }
            set { name = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
    }
    //End User class
    //Massage class begin
    [Serializable]
    class Massage
    {
        //set of field
        private string courceid;
        private string text;
        public Massage(string courceid, string text)
        {
            this.courceid = courceid;
            this.text = text;
        }
        //set of properties
        public string CourseId
        {
            get { return courceid; }
            set { courceid = value; }
        }
        public string Text
        {
            get { return text; }
            set { text = value; }
        }
        //set of method
        public void printmassage()
        {
            Console.WriteLine("The massage is: \r\n {0}", text);
        }
    }
    //End massage class
    //Student class begin
    [Serializable]
    class Student : User
    {        
        private int total_credit_hours;
        private double gpa;
        private bool enable = true;
        public int TotalCreditHours
        {
            get { return total_credit_hours; }
            set { total_credit_hours = value; }
        }
        public double GPA
        {
            get { return gpa; }
            set { gpa = value; }
        }
        public bool Enable
        {
            get { return enable; }
            set { enable = value; }
        }
        //constructor
        public Student(string username, string password, int total_credit_hour, double gpa, bool enable)
        {
            this.UserName = username;
            this.Password = password;
            this.total_credit_hours = total_credit_hour;
            this.gpa = gpa;
            this.enable = enable;
        }
        public Student() { }
        //set of method
        public void print_for_admin()
        {
            Console.WriteLine("The student name: {0} , password: {1} , Total credit hour: {2} , GPA: {3} , Active account is: {4}", UserName, Password, TotalCreditHours, GPA, Enable);
        }
        public void print_for_studentname()
        {
            Console.WriteLine(" The student name: {0} ", UserName);
        }
        public static void View_Incoming_Massage(Student student)
        {

            List<Course> list = new List<Course>();
            list = Server.ReturnCourseList();
            //display all course of the student is teach
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Show_stady_cource(student);
            }
            //enter course id
            errorinputsteps:
            Console.WriteLine("Enter Course ID: ");
            string courseid = Console.ReadLine();
            for(int i = 0; i < list.Count; i++) 
            {
                if(courseid == list[i].Id) 
                {
                    goto nextsteps;
                }
            }
            Console.WriteLine("Course id is incorrect or course isn't found.");
            goto errorinputsteps;
            nextsteps:
            List<Massage> massages = new List<Massage>();
            massages = Server.ReturnMassageList();
            for (int i = 0; i < massages.Count; i++)
            {
                if (massages[i].CourseId == courseid)
                {
                    massages[i].printmassage();
                }
            }
        }
        public static void Enable_Or_Disable_Account(bool Action)
        {
            List<Student> msList = new List<Student>();
            msList = Server.ReturnStudentList();
            incorrectinput:
            Server.Veiw_Student_Account_mode(Action);
            Console.WriteLine("enter student name to apply Action: ");
            string student = Console.ReadLine();
            for (int i = 0; i < msList.Count; i++) 
            {
                if (msList[i].UserName == student) 
                {
                    goto correctinput;
                }
            }
            Console.WriteLine("Student name isn't correct or not found. ");
            goto incorrectinput;
            correctinput:
            int index = 0;
            for (int i = 0; i < msList.Count; i++)
            {
                if (msList[i].UserName == student)
                {
                    msList[i].Enable = Action;
                    index= i;
                }
            }
            Server.StoreNewData(msList);
            Console.WriteLine("Successfull.");
        }
        
        public static void View_Grade_for_Specific_Course(string studentname) 
        {
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();           
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            for (int i = 0; i < courses.Count; i++)
            {
                for (int j = 0; j < courses[i].Stdlist.Count; j++)
                {
                    if (studentname == courses[i].Stdlist[j].UserName)
                    {
                        courses[i].print_for_coursename();
                        break;
                    }

                }
            }
            errorinputcourse:
            Console.WriteLine("Enter course id:");
            string courseid = Console.ReadLine();
            for (int i = 0; i < courses.Count; i++) 
            {
                if (courses[i].Id == courseid) 
                {
                    goto nextstep;
                }
            }
            Console.WriteLine("Course id is incorrect or course isn't found.");
            goto errorinputcourse;
            nextstep:
            for (int i = 0;i < grades.Count; i++) 
            {
                if(studentname == grades[i].StudentName && courseid == grades[i].Course.Id) 
                {
                    grades[i].printgrade();
                    goto finaly;
                }
            }
            Console.WriteLine("The teacher has not raised the marks yet");
        finaly:
            Console.WriteLine("Sucsessful");
        }
        public static void View_Academic_Record(string studentname) 
        {
            List<Student> students = new List<Student>();
            students = Server.ReturnStudentList();
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            for (int i = 0; i < students.Count; i++) 
            {
                if(studentname == students[i].UserName) 
                {
                    Console.WriteLine("The GPA is : {0} , Total credit hour is : {1}", students[i].GPA, students[i].total_credit_hours);
                }
            }
            foreach (Grade grade in grades)
            {
                if (studentname == grade.StudentName)
                {
                    grade.printgrade();
                }
            }

        }
    }
    //End Student Class
    //start Teacher class
    [Serializable]
    class Teatcher : User
    {
        private Massage massage;
        public Massage Massage
        {
            get { return massage; }
        }
        //constructor
        public Teatcher(string username, string password)
        {
            this.UserName = username;
            this.Password = password;
        }
        public Teatcher() { }
        //set of method
        public void print_for_admin()
        {
            Console.WriteLine("The teatcher name: {0} , password: {1} ", UserName, Password);
        }
        public void print_for_admin_withoutpass()
        {
            Console.WriteLine("The teatcher name: {0} ", UserName);
        }
        public void Send_Massage(string text, string courseid)
        {
            Massage massage = new Massage(courseid, text);
            List<Massage> massages = new List<Massage>();
            massages = Server.ReturnMassageList();
            massages.Add(massage);
            //fS.Close();
            FileStream fS = new FileStream("massage.txt", FileMode.Create);
            BinaryFormatter  bw = new BinaryFormatter();
            for (int i = 0; i < massages.Count; i++)
            {
                bw.Serialize(fS, massages[i]);
            }
            fS.Close();
        }
        public static void Upload_Grade(string teachername)
        {
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            List<Teatcher> teatchers = new List<Teatcher>();
            teatchers = Server.ReturnTeatcherList();
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            for (int i = 0; i < courses.Count; i++)
            {
                for (int j = 0; j < courses[i].Stdlist.Count; j++)
                {
                    if (teachername == courses[i].Name_teatcher)
                    {
                        courses[i].print_for_coursename();
                        break;
                    }
                }
            }
            Course courseSelect = new Course();
            erroR:
            Console.WriteLine("Enter course id:");
            string courceid = Console.ReadLine();
            for (int i = 0; i < courses.Count; i++) 
            {
                if(courceid == courses[i].Id) 
                {
                    goto nextstept;
                }
            }
            Console.WriteLine("Course id is incorrect or course isn't found.");
            goto erroR;
            nextstept:
            int indexcourse=0;
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Id == courceid)
                {
                    courseSelect = courses[i];
                    indexcourse = i;
                    break;
                }
            }
            correctvalue22:
            for (int i = 0;i < courseSelect.Stdlist.Count; i++) 
            {
                courseSelect.Stdlist[i].print_for_studentname();
            }
            Console.WriteLine("Please enter name student add to cource ");
           // Adminstrator.Disply_All_Student_Name();
            string name = Console.ReadLine();
            int studentindex = 0;
            string student = "";
            if (name =="omar"  ) { studentindex = 1; student = "omar";  }
            if (name == "samer") { studentindex = 2; student = "samer"; }
            if (name == "ruba" ) { studentindex = 3; student = "ruba";  }
            if (name == "reem" ) { studentindex = 4; student = "reem";  }
            if (studentindex == 0)
            { Console.WriteLine("plaese enter correct value:"); goto correctvalue22; }
            Console.WriteLine("Enter the grad");
            double grade = Convert.ToDouble(Console.ReadLine());
            grades.Add(new Grade(student, courseSelect, grade));
            FileStream fileStream = new FileStream("grade.txt", FileMode.Create);
            fileStream.Close();
            Server.StoreNewData(grades);
            /*
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            for (int i = 0; i < grades.Count; i++)
            {
                binaryFormatter.Serialize(fileStream, grades[i]);
            }
            fileStream.Close();
            */
            List<Student> students = new List<Student>();
            students = Server.ReturnStudentList();
            students[studentindex - 1].TotalCreditHours -= courses[indexcourse].CrediteHour;
            students[studentindex - 1].GPA = (((students[studentindex - 1].GPA * students[studentindex - 1].TotalCreditHours) + (grade * courseSelect.CrediteHour)) / ((students[studentindex - 1].TotalCreditHours) + courseSelect.CrediteHour));
            students[studentindex - 1].TotalCreditHours += courses[indexcourse].CrediteHour;
            fileStream = new FileStream("student.txt", FileMode.Create);
            fileStream.Close();
            Server.StoreNewData(students);
            /*
            binaryFormatter = new BinaryFormatter();
            for (int i = 0; i < students.Count; i++)
            {
                binaryFormatter.Serialize(fileStream, students[i]);
            }
            fileStream.Close();
            */
        }
        public static void View_Grade_for_Specific_Course(string teachername) 
        {
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            for (int i = 0; i < courses.Count; i++)
            {
                for (int j = 0; j < courses[i].Stdlist.Count; j++)
                {
                    if (teachername == courses[i].Name_teatcher)
                    {
                        courses[i].print_for_coursename();
                        break;
                    }
                }
            }
            Console.WriteLine("Enter course id:");
            string courseid = Console.ReadLine();
            for (int i=0; i < courses.Count; i++)
            {
                if(courseid == courses[i].Id) 
                {
                    goto nnext;
                }
            }
            Console.WriteLine("Course id is incorrect or course isn't found.");
            nnext:
            for (int i = 0; i < grades.Count; i++)
            {
                if (courseid == grades[i].Course.Id)
                {
                    Grade.printgrade(grades[i]);
                }
            }
        }
    }

    [Serializable]
    class Course
    {
        //set of field
        private string id;// uniqe
        private int credit_hour;
        private int capcity;
        private string name_teatcher;
        private List<Student> stdlist;
        //set of propertise
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        public int CrediteHour
        {
            get { return credit_hour; }
            set { credit_hour = value; }
        }
        public int Capcity
        {
            get { return capcity; }
            set { capcity = value; }
        }
        public string Name_teatcher
        {
            get { return name_teatcher; }
            set { name_teatcher = value; }
        }
        public List<Student> Stdlist
        {
            get { return stdlist; }
        }
        public string Stdlistfun(int index)
        {
            return stdlist[index].UserName;
        }

        //constructor
        public Course(string id, int credit_hour, int capacity, string teatcher, List<Student> students)
        {
            this.id = id;
            this.credit_hour = credit_hour;
            this.capcity = capacity;
            this.name_teatcher = teatcher;
            this.stdlist = students;
        }
        public Course() { }
        //set of method

        public void Show_stady_cource(Student student)
        {
            for (int i = 0; i < stdlist.Count; i++)
            {
                if (stdlist[i].UserName == student.UserName)
                {
                    Console.WriteLine(Id);
                }
            }
        }
        
        public static void Add_Course()
        {
            Console.WriteLine("Please enter CourseID , Cridit Hour , Capcity : ");
            string courseid = Console.ReadLine();
            int credithour = Convert.ToInt32(Console.ReadLine());
            int capacity = Convert.ToInt32(Console.ReadLine());
            correctvalue:
            Console.WriteLine("Please enter teacher name to cource 1,2 or 3");
            Server.Disply_All_Teatcher_Withoutpass();
            string teacherr = Console.ReadLine();
            if (teacherr == "1") { teacherr = "ahmad"; goto correctvalue2; }
            if (teacherr == "2") { teacherr = "ali"; goto correctvalue2; }
            if (teacherr == "3") { teacherr = "rashed"; goto correctvalue2; }
                if (teacherr != "1" || teacherr != "2" || teacherr != "3") 
            { Console.WriteLine("plaese enter correct value:");goto correctvalue; }
            correctvalue2:
            
            Console.WriteLine("Please enter name student add to cource 1,2,3 or 4");
            Server.Disply_All_Student_Name();            
            string student = Console.ReadLine();
            int studentindex = Convert.ToInt32(student);
            if (student == "1") { student = "omar"; goto yes; }
            if (student == "2") { student = "samer"; goto yes; }
            if (student == "3") { student = "ruba"; goto yes; }
            if (student == "4") { student = "reem"; goto yes; }
            if (student != "1" || student != "2" || student != "3" || student != "4") 
            { Console.WriteLine("plaese enter correct value:"); goto correctvalue2; } 
            //*******************************************
            yes:
            List<Student> students = new List<Student>();
            List<Student> studentref = new List<Student>();
            students = Server.ReturnStudentList();
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].UserName == student)
                {
                    if (capacity > studentref.Count)
                    {
                        students[i].TotalCreditHours += credithour;
                        studentref.Add(students[i]);
                        
                    }
                    else
                    {
                        Console.WriteLine("Course is Full");
                        goto Create;
                    }
                }
            }
        //*********************************************

        more:
            if (capacity == studentref.Count)
            {
                Console.WriteLine("Course is Full");
                goto Create;
            }
            correctvalue3:
            Console.WriteLine("If you want to add more students, enter 1, 2, 3, and 4, or press 0 to create the course:");            
            string more = Console.ReadLine();
            if (more != "0")
            {

                if (more == "1") { more = "omar"; goto yess; }
                if (more == "2") { more = "samer"; goto yess; }
                if (more == "3") { more = "ruba"; goto yess; }
                if (more == "4") { more = "reem"; goto yess; }
                if (more != "1" || more != "2" || more != "3" || more != "4")
                { Console.WriteLine("plaese enter correct value:"); goto correctvalue3; }
                yess:
                for (int i = 0; i < 4; i++)
                {
                    if (students[i].UserName == more)
                    {
                        if (capacity > studentref.Count)
                        {
                            students[i].TotalCreditHours += credithour;
                            studentref.Add(students[i]);
                        }
                    }
                }
                goto more;
            }
        Create:
            Course course = new Course(courseid, credithour, capacity, teacherr, studentref);
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            if (!courses.Contains(course))
            {
                Server.StoreServer(course);
                Console.WriteLine("Successfull");
            }
            else 
            {
                Console.WriteLine("The course is already found in server");
            }
            Server.StoreNewData(students);
        } 
    

        public void print_for_admincource()
        {

            Console.WriteLine(" The CourceID is: {0} , Credit Hours: {1} , Capacity: {2} , Teacher: {3}", id, credit_hour, capcity, name_teatcher);
            foreach (Student student in stdlist)
                student.print_for_studentname();
        }
        public void print_for_coursename()
        {
            Console.WriteLine("Course id : {0}", Id);

        }
        public static void View_Full_Information_Of_Cource()
        {
            Server.Display_All_Course();
            Console.WriteLine("Successfull.");
        }
        public static void Add_Student_Course()
        {
            
            List<Student> stdlist = new List<Student>();
            stdlist = Server.ReturnStudentList();
            correctvalue:
            Console.WriteLine("Please enter name student add to cource 1,2,3 or 4");
            Server.Disply_All_Student_Name();
            int studentindex = Convert.ToInt32(Console.ReadLine());
            string student = "";
            if (studentindex == 1) { student = "omar"; }
            if (studentindex == 2) { student = "samer"; }
            if (studentindex == 3) { student = "ruba"; }
            if (studentindex == 4) { student = "reem"; }
            if (student == "") 
            {
                Console.WriteLine("Please Enter correct value:"); goto correctvalue;
            }
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            //to print all courses to which you can add a student
            List<Course> courseedit = new List<Course>();
            courseedit = Server.ReturnCourseList();
            int count = courses.Count;
            int self = count;
            int[]arrcount = new int[count];
            for (int i = 0; i < courses.Count; i++)
            {
                arrcount[i] = courseedit[i].Stdlist.Count;
            }
            for (int i = 0; i < self; i++)
            {
                for (int j = 0; j <arrcount[i]; j++)
                {
                    if (student == courses[i].stdlist[j].UserName)
                    {
                        courseedit[i].Id="xxxx";
                        
                        break;
                    }
                }
            }
            Console.WriteLine("These are all courses to which you can add a student");
            for (int i = 0; i < count; i++)
            {
                if (courseedit[i].Id != "xxxx" && courseedit[i].Stdlist.Count != courseedit[i].Capcity)
                {
                    courseedit[i].print_for_coursename();
                }
            }
            errorinput:
            Console.Write("please enter cource name:");
            string coursetypewilladd = Console.ReadLine();
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Id == coursetypewilladd) 
                {
                    goto next;
                }
            }
            Console.WriteLine("Course name isn't correct or not found. ");
            goto errorinput;
            next:
            for (int i = 0; i < courses.Count; i++)
            {
                for (int j = 0; j < courses[i].stdlist.Count; j++)
                {
                    if (courses[i].Id == coursetypewilladd )
                    {  
                            if (courses[i].Capcity > courses[i].stdlist.Count)
                            {
                                courses[i].stdlist.Add(stdlist[studentindex - 1]);
                                stdlist[studentindex - 1].TotalCreditHours += courses[i].CrediteHour;

                            break;
                            }
                            else
                            {
                                Console.WriteLine("The Course is Full");
                                Console.WriteLine("Fail Addition");
                                break;
                            }                        
                    }
                }
            }
            Server.StoreNewData(courses);
            Server.StoreNewData(stdlist);
            Console.WriteLine("Successfull.");
        }        
    }
    //***********************************************************************************************************************************
    [Serializable]
    class Grade
    {
        //set of field
        private string student_name;
        private Course cource;
        private double grade;
        //set of properties
        public Grade(string student_name, Course cource, double grade) 
        {
            this.student_name = student_name;
            this.cource = cource;
            this.grade = grade;
        }
        public string StudentName
        {
            get { return student_name; }
            set { student_name = value; }
        }
        public Course Course
        {
            get { return cource; }
            set { cource = value; }
        }
        public double Grade_
        {
            get { return grade; }
            set { grade = value; }
        }
        //set of method
        public static void printgrade(Grade grade) 
        {
                Console.WriteLine("Student name is:{0} , CourseID is:{1} , Grade is:{2}", grade.StudentName, grade.Course.Id, grade.grade);
        }
        public void printgrade()
        {
            Console.WriteLine(" CourseID is:{0} , Grade is:{1}", Course.Id, grade);
        }
        public static void InsertGradeWithOutEffict() 
        {
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            Console.WriteLine("Please enter name student add to cource 1,2,3 or 4");
            Server.Disply_All_Student_Name();
            int studentindex = Convert.ToInt32(Console.ReadLine());
            string student = "";
            if (studentindex == 1) { student = "omar"; }
            if (studentindex == 2) { student = "samer"; }
            if (studentindex == 3) { student = "ruba"; }
            if (studentindex == 4) { student = "reem"; }
            List<Course> courses = new List<Course>();
            courses = Server.ReturnCourseList();
            Server.PrintAllCourseStudy(student);
            Course courseSelect = new Course();
            Console.WriteLine("Enter course id:");
            string courceid = Console.ReadLine();
            for(int i = 0;i < courses.Count; i++) 
            {
                if (courses[i].Id == courceid)
                {
                    courseSelect = courses[i];
                }
            }
            Console.WriteLine("Enter the grad");
            double grade = Convert.ToDouble(Console.ReadLine());
            Grade gradeinsert = new Grade(student,courseSelect,grade);
            grades.Add(gradeinsert);
            FileStream fileStream = new FileStream("grade.txt", FileMode.Create);
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            for(int i = 0; i < grades.Count; i++) 
            {                      
                binaryFormatter.Serialize(fileStream, grades[i]);  
            }
             fileStream.Close();
        }
        public static void printallgradefile() 
        {
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            for (int i = 0;i < grades.Count; i++) 
            {
                Grade.printgrade(grades[i]);
            }
        }
    }
    //***********************************************************************************************************************************
    [Serializable]
    class Adminstrator :User
    {
        public Adminstrator() 
        {
        this.UserName = "admin";
        this.Password = "00";
        }
        //adminstrator method
        //To Registration Student*******************
        public static void Register_Student()
        {
            Console.WriteLine("Registration Student:-");
            Console.WriteLine("Please Enter username,password,totalchs,gpa,enable");
            string username = Console.ReadLine();
            string password = Console.ReadLine();
            int totalchs = Convert.ToInt32(Console.ReadLine());
            double gpa = Convert.ToDouble(Console.ReadLine());
            bool enable = Convert.ToBoolean(Console.ReadLine());
            Student student = new Student(username, password, totalchs, gpa, enable);
            Server.StoreServer(student);
        }
        //To Registration Teatchers*******************
        public static void Register_Teatcher()
        {
            Console.WriteLine("Registration Teatcher: ");
            Console.WriteLine("Please Enter username,password");
            string username = Console.ReadLine();
            string password = Console.ReadLine();
            Teatcher teatcher = new Teatcher(username, password);
            Server.StoreServer(teatcher);
        }
        public static void Enable() 
        {
            List<Student> students = new List<Student>();
            students=Server.ReturnStudentList();
            List<Grade> grades = new List<Grade>();
            grades = Server.ReturnGradeList();
            for(int i = 0; i < students.Count; i++) 
            {
                if (students[i].GPA > 3.3) 
                {
                    students[i].Enable = true;
                }
                else 
                {
                    students[i].Enable=false;
                }
            }
            Server.StoreNewData(students);
        }
    }
    //***********************************************************************************************************************************
    internal class Program
    {
        static void Main(string[] args)
        {
            bool flag = true;
            while (flag)
            {
            //main userinterface  *********************************************************************************************************************************************************************************************
            errorback:
                Console.Write("1 - Login as Adminstrator\r\n" +
                              "2 - Login as Student\r\n" +
                              "3 - Login as Teatcher\r\n" +
                              "4 - Exit\r\n");
                Console.WriteLine("please enter your account type: ");
                string x = Console.ReadLine();
                //Adminstrator userinterface **********************************************************************************************************************************************************************************
                if (x == "1")
                {
                    Adminstrator adminstrator = new Adminstrator();

                    goto nextstd;
                error:
                    Console.WriteLine("To Again Login Press 1 \r\nPress any key to back \r\n ");
                    if (Console.ReadLine() != "1") { goto errorback; }
                nextstd:
                    Console.WriteLine("Please enter username and password for adminstration: ");
                    Console.Write("username: ");
                    string user = Console.ReadLine();
                    Console.Write("password: ");
                    string pass = Console.ReadLine();
                    if (adminstrator.Password == pass && adminstrator.UserName == user)
                    {
                        bool flagadmin = true;
                        while (flagadmin)
                        {

                            Console.WriteLine(
                                              "1 -  Add new cource . \r\n" +
                                              "2 -  Add student to a course. \r\n" +
                                              "3 -  to view full information of all course. \r\n" +
                                              "4 -  to Enable or disable student account \r\n" +
                                              "5 -  Logout \r\n"+
                                              "6 - Enable\r\n");
                            /*
                            All function from 6 to 11 are developer specific
                            "61 -  to register student . \r\n" +
                            "71 -  to register teatcher . \r\n" +
                            "81 -  to Display All student account . \r\n" +
                            "91 -  to Display All teatcher . \r\n"+
                            "101 - to insert grade without effict. \r\n"+
                            "111 - to display all grade in database.");*/
                            string choise = Console.ReadLine();
                            //To Registration student
                            /*
                            if (choise == "61")
                            {
                                Adminstrator.Register_Student();
                            }
                            //To Registration Teatcher
                            if (choise == "71")
                            {
                                Adminstrator.Register_Teatcher();
                            }*/
                            //Display All Student
                            if (choise == "81")
                            {
                                Server.Disply_All_Student();
                            }/*
                            //Display All Teatcher
                            if (choise == "91")
                            {
                                Server.Disply_All_Teatcher();
                            }
                            */
                            //Add new course to collection of course
                            if (choise == "1")
                            {
                                again:
                                try
                                {
                                    Course.Add_Course();
                                }
                                catch(Exception f) 
                                {
                                    Console.WriteLine (f.Message);
                                    goto again;
                                }
                            }
                            //Add student to any cource
                            if (choise == "2")
                            {
                                again2:
                                try
                                {
                                    Course.Add_Student_Course();
                                }
                                catch(Exception f) 
                                {
                                    Console.WriteLine (f.Message);
                                    goto again2;
                                }
                            }
                            //View Fullinformation of all course
                            if (choise == "3")
                            {
                            again22:
                                try
                                {
                                    Course.View_Full_Information_Of_Cource();
                                }
                                catch (Exception f)
                                {
                                    Console.WriteLine(f.Message);
                                    goto again22;
                                }
                                
                            }
                            //Enable of Disable student account
                            if (choise == "4")
                            {
                                again3:
                                try
                                {
                                    again4:
                                    Console.WriteLine("what action he wants to do (Enable or Disable)");
                                    Console.WriteLine("1 - Enable Accound \r\n" + "2 - Disable Account \r\n");
                                    bool Action = false; 
                                    string action = Console.ReadLine();
                                    if (action == "1" || action == "Enable" || action == "enable")
                                    {
                                        Action = true;
                                    }
                                    if(action == "2" || action == "Disable" || action == "disable") 
                                    {
                                        Action = false;
                                    }
                                    if(action != "1" && action != "Enable" && action != "enable" && action != "2" && action != "Disable" && action != "disable")
                                    {
                                        Console.WriteLine("Please enter correct value 1 or 2");
                                        goto again4;
                                    }
                                    Student.Enable_Or_Disable_Account(Action);
                                }
                                catch(Exception e) 
                                {
                                    Console.WriteLine (e.Message);
                                    goto again3;
                                }
                            }
                            //Back to User Interface
                            if (choise == "5")
                            {
                                goto errorback;
                            }
                            /*
                            if(choise == "101") 
                            {
                                Grade.InsertGradeWithOutEffict();
                            }*/
                            if (choise == "111") 
                            {
                                Grade.printallgradefile();
                            }
                            if((choise == "6")) 
                            {
                                Adminstrator.Enable();
                            }
                            
                            
                        }
                    }
                    else
                    {
                        Console.WriteLine("Field Login. \r\nUsername or password is incorrect \r\n"); goto error;
                    }
                }
                //end Adminstrator*********************************************************************************************************************************************************************************************
                //Student******************************************************************************************************************************************************************************************************
                if (x == "2")
                {
                    goto nextstd;
                field:
                    Console.WriteLine("To Again Login Press 1 \r\nPress any key to back \r\n");
                    if (Console.ReadLine() != "1") { goto errorback; }
                nextstd:

                    Console.WriteLine("Please enter username and password for student: ");
                    Console.Write("username: ");
                    string user = Console.ReadLine();
                    Console.Write("password: ");
                    string pass = Console.ReadLine();
                    Student student;
                    List<Student> stList = new List<Student>();
                    stList = Server.ReturnStudentList();
                    for (int i = 0; i < stList.Count; i++)
                    {
                        if (stList[i].UserName == user && stList[i].Password == pass && stList[i].Enable == true)
                        {
                            student = stList[i]; goto flagstd;
                        }
                    }
                    Console.WriteLine("Field Login.\r\n" + "incorrect username or password or account is disabled\r\n"); goto field;
                flagstd:
                    bool flagstd = true;
                    while (flagstd)
                    {
                        Console.WriteLine("1 - view incoming massages : \r\n" +
                                          "2 - view grade for a specific cource : \r\n" +
                                          "3 - view academic record : \r\n" +
                                          "4 - Logout\r\r\n"+
                                          "Enter your choice:\r\n");
                        string choisestd = Console.ReadLine();
                        if (choisestd == "1")
                        {
                            again2222:
                            try
                            {
                                Student.View_Incoming_Massage(student);
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again2222;
                            }
                        }
                        if (choisestd == "2") 
                        {
                            
                        again2333:
                            try
                            {
                                Student.View_Grade_for_Specific_Course(user);
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again2333;
                            }
                        }
                        if (choisestd == "3")
                        {
                            
                        again2555:
                            try
                            {
                                Student.View_Academic_Record(user);
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again2555;
                            }
                        }
                        if (choisestd == "4") { goto errorback; }
                    }
                }
                //End Student**************************************************************************************************************************************************************************************************
                //Teatcher*****************************************************************************************************************************************************************************************************
                if (x == "3")
                {
                    goto nextthcr;
                field:
                    Console.WriteLine("To Again Login Press 1 \r\nPress any key to back \r\n");
                    if (Console.ReadLine() != "1") { goto errorback; }
                nextthcr:

                    Console.WriteLine("Please enter username and password for teacher: ");
                    Console.Write("username: ");
                    string user = Console.ReadLine();
                    Console.Write("password: ");
                    string pass = Console.ReadLine();
                    List<Teatcher> stList;
                    stList = Server.ReturnTeatcherList();
                    Teatcher teatcher;
                    for (int i = 0; i < stList.Count; i++)
                    {
                        if (stList[i].UserName == user && stList[i].Password == pass)
                        {
                            teatcher = stList[i]; goto flagstd;
                        }
                    }
                    Console.WriteLine("Field Login. \r\nUsername or password is incorrect");  goto field;
                flagstd:
                    bool flagstd = true;
                    while (flagstd)
                    {
                        Console.WriteLine("1 - to Upload grades for a specific course : \r\n" +
                                          "2 - to Send message to students of a specific course : \r\n" +
                                          "3 - to View grades for a specific course : \r\n" +
                                          "4 - Logout\r\r\n" +
                                          "Enter your choice:\r\n");
                        string choisestd = Console.ReadLine();
                        if (choisestd == "1") 
                        {
                            
                        again2888:
                            try
                            {
                                Teatcher.Upload_Grade(user);
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again2888;
                            }
                        }
                        if (choisestd == "2")
                        {
                            again200:
                            try
                            {
                             erback:
                            Server.Display_Courseid_teatched(teatcher);                          
                            Console.WriteLine("Enter course id to be sent to students : ");
                            string courseid = Console.ReadLine(); 
                            if(Server.Chick_if_course_found(courseid))
                            {
                            Console.WriteLine("Write massage: ");
                            string text = Console.ReadLine();
                            teatcher.Send_Massage(text, courseid); 
                            }
                            goto erback;
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again200;
                            }
                        
                                       
                        }
                        if (choisestd == "3")
                        {
                            
                        again2:
                            try
                            {
                                Teatcher.View_Grade_for_Specific_Course(user);
                            }
                            catch (Exception f)
                            {
                                Console.WriteLine(f.Message);
                                goto again2;
                            }
                        }
                        if (choisestd == "4") { goto errorback; }
                    }
                }
                //End Teatcher*************************************************************************************************************************************************************************************************
                //Exit ********************************************************************************************************************************************************************************************************
                if (x == "4")
                {
                    flag = false;
                }
            }
        }
    }
}
