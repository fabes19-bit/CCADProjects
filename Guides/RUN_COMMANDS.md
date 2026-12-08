# MSSA CCAD — Running Directory of `dotnet run` Commands

Quick-reference commands to run every project in `C:\Users\Administrator\CCADProjects`.

---

## Quick Run Shortcuts

- **Run from inside any project folder:**
  ```powershell
  dotnet run
  ```
- **Run without rebuilding (faster if code didn't change):**
  ```powershell
  dotnet run --no-build --project "C:\Users\Administrator\CCADProjects\<ProjectName>"
  ```
- **Auto-rerun whenever you save a file:**
  ```powershell
  dotnet watch run --project "C:\Users\Administrator\CCADProjects\<ProjectName>"
  ```
- **In VS Code:** Open `Program.cs` and press `F5` (Debug) or `Ctrl+F5` (Run without debugging).

---

## Week 1 — Introduction to Programming (10975)

| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment1_1** | Compare two integers for equality | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_1"` |
| **Assignment1_2** | First 10 natural numbers & sum | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_2"` |
| **Assignment1_3** | Simple Calculator menu (+, -, *, /) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_3"` |
| **Assignment1_3_1** | Area Calculator (Triangle, Square, Rectangle) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_3_1"` |
| **Assignment1_3_2** | Array declarations, properties & methods | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_3_2"` |
| **Assignment1_3_3** | Read array elements & print in reverse | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_3_3"` |
| **Assignment1_4** | Combined: Point struct + Student class | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_4"` |
| **Assignment1_4_1** | Point struct (compare X coordinates) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_4_1"` |
| **Assignment1_4_2** | Student class with private fields & public properties | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment1_4_2"` |

---

## Week 2 — OOP, Overloading, Abstraction & File I/O (10975)

| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment2_1** | Combined: Pet/Dog hierarchy + Maths overloading | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_1"` |
| **Assignment2_1_1** | Class hierarchy (`Pet` -> `Dog` -> breeds) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_1_1"` |
| **Assignment2_1_2** | `Maths` class with overloaded `public static` methods | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_1_2"` |
| **Assignment2_2** | Abstract `Shape` (`Circle`, `Square`) area calculator | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_2"` |
| **Assignment2_3** | Combined: File I/O + Tip Calculator | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_3"` |
| **Assignment2_3_1** | Write & read dummy details with `BasicDetails.txt` | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_3_1"` |
| **Assignment2_3_2** | Tip calculator using `:C` and `:P` format specifiers | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_3_2"` |
| **Assignment2_4_1** | Sum of all elements in an integer array | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_4_1"` |
| **Assignment2_4_2** | Find the largest of three numbers | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_4_2"` |
| **Assignment2_4_3** | Determine XY coordinate quadrant (or axis/origin) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment2_4_3"` |

---

## Week 3 — Programming in C# (20483)

### Assignments 3.1 — Strings, Loops & Arrays
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment3_1** | Combined Runner: All 4 Assignment 3.1 questions | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_1"` |
| **Assignment3_1_1** | Return even numbers 2–98 using `StringBuilder` | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_1_1"` |
| **Assignment3_1_2** | `IfYearIsLeap` method (Gregorian leap year rules) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_1_2"` |
| **Assignment3_1_3** | Count space characters in a string | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_1_3"` |
| **Assignment3_1_4** | Replace first occurrence of 2 consecutive 1s with 0s | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_1_4"` |

### Assignments 3.2 — 2D Arrays, Operator Overloading, `params`/`out` & Search
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment3_2** | Combined Runner: All 5 Assignment 3.2 questions | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2"` |
| **Assignment3_2_1** | 2D rectangular array formatted in matrix layout (`\| 2 \| 3 \| 4 \|`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2_1"` |
| **Assignment3_2_2** | Addition of two square matrices of the same size | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2_2"` |
| **Assignment3_2_3** | `Circle` class overloading `+` and `-` operators for area calculations | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2_3"` |
| **Assignment3_2_4** | Calculate total & average using `params double[]` and `out` parameters | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2_4"` |
| **Assignment3_2_5** | Array linear search returning 0-based index or `-1` | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_2_5"` |

### Assignments 3.3 — Windows Forms Controls, `enum` & Student Grid CRUD
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment3_3** | Windows Forms: Student Management System (`Student` class, `MonthOfAdmission` enum, `DataGridView` CRUD) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_3"` |
| **Assignment3_3_2** | Windows Forms: Student Management System (Dedicated Q2 project) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_3_2"` |

### Assignments 3.4 — Windows Forms, Abstract Base Class & Inheritance
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment3_4** | Windows Forms: Coffee Menu Manager (`abstract class Beverage` -> `Coffee : Beverage`, `List<Coffee>`, `DataGridView` Add/Delete) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment3_4"` |

---

## Week 4 — Programming in C# (20483)

### Assignments 4.1 — `Dictionary<TKey, TValue>` Phone Book & `ICalculator` Interface
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment4_1** | Windows Forms: Personal Phone / Address Book (`Person` class, `Dictionary<string, Person>`, Grid Display, Add, Delete with confirmation, Search by name) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_1"` |
| **Assignment4_1_2** | Windows Forms: Calculator using `ICalculator` interface implemented by `Math` class | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_1_2"` |

### Assignments 4.2 — Mini Learning Management System (Teacher Role)
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment4_2** | Multi-Form Windows Forms: Teacher Login (`Teacher`/`Admin`) -> Student Dashboard (`Student` class, `List<Student>`, Add/Delete, Highest GPA `.txt` export) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_2"` |

### Assignments 4.3 — Tiered Billing & Array Frequency / Uniqueness
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment4_3** | Combined Runner: All 3 Assignment 4.3 questions | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_3"` |
| **Assignment4_3_1** | Customer Electricity Bill calculator (tiered rates + 15% surcharge over `$400`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_3_1"` |
| **Assignment4_3_2** | Count frequency of each element in an array | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_3_2"` |
| **Assignment4_3_3** | Print all unique elements in an array | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment4_3_3"` |

---

## Week 5 — Data Structures and Algorithms

### Assignment 5.1 — Digit Math, Integer Palindrome & `HashSet<T>`
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment5_1** | Combined Runner: All 3 Assignment 5.1 questions | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_1"` |
| **Assignment5_1_1** | Integer Palindrome check (`121 -> true`, `-121 -> false`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_1_1"` |
| **Assignment5_1_2** | Sum of individual digits of a given number (`1234 -> 10`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_1_2"` |
| **Assignment5_1_3** | Detect duplicates in `int[]` using `HashSet<int>` | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_1_3"` |

### Assignment 5.2 — String Scanning & Recursion
| Project | Description | Run Command |
| :--- | :--- | :--- |
| **Assignment5_2** | Combined Runner: All 4 Assignment 5.2 questions | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_2"` |
| **Assignment5_2_1** | Length of last word (`"   fly me   to   the moon  " -> 4`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_2_1"` |
| **Assignment5_2_2** | Print first `n` natural numbers (`1..n`) via recursion | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_2_2"` |
| **Assignment5_2_3** | Print numbers `n` down to `1` via recursion | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_2_3"` |
| **Assignment5_2_4** | Check if string is Palindrome using recursion (`RADAR`) | `dotnet run --project "C:\Users\Administrator\CCADProjects\Assignment5_2_4"` |

---

## Challenge Questions

| Project | Description | Run Command |
| :--- | :--- | :--- |
| **ChallengeQuestion1** | Fahrenheit temperature to weather state | `dotnet run --project "C:\Users\Administrator\CCADProjects\ChallengeQuestion1"` |
| **ChallengeQuestion2** | User ID & password login (3-attempt lockout) | `dotnet run --project "C:\Users\Administrator\CCADProjects\ChallengeQuestion2"` |
| **ChallengeQuestion3** | Number & width descending triangle pattern | `dotnet run --project "C:\Users\Administrator\CCADProjects\ChallengeQuestion3"` |
| **ChallengeQuestion4** | Student roll no, marks, total, percentage & division | `dotnet run --project "C:\Users\Administrator\CCADProjects\ChallengeQuestion4"` |
