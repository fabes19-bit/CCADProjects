# MSSA CCAD — Running Cohort Study Guide (C# / .NET)

A living study guide tracking every core programming and OOP concept covered in the **MSSA CCAD** cohort, linked to your completed projects.

---

## Week 1 — C# Fundamentals (10975)

### 1. Variables, Data Types & Console I/O
- **Projects:** `Assignment1_1`, `ChallengeQuestion1`, `ChallengeQuestion2`
- **Common Value Types:** `int` (whole numbers), `double` (floating point), `float` (single-precision, suffix `f`), `decimal` (high-precision money/financial, suffix `m`), `char` (single character in `' '`), `bool` (`true`/`false`).
- **Reference Type:** `string` (text in `" "`).
- **Safe Input Parsing:**
  ```csharp
  // Convert (throws FormatException on bad input):
  int num = Convert.ToInt32(Console.ReadLine());

  // TryParse (recommended — avoids crashing on invalid input):
  if (double.TryParse(Console.ReadLine(), out double temp))
  {
      // use temp safely
  }
  ```

### 2. Control Flow (Conditionals & Loops)
- **Projects:** `Assignment1_1`, `Assignment1_2`, `Assignment1_3`, `Assignment1_3_1`, `Assignment2_4_2`, `Assignment2_4_3`, `ChallengeQuestion1`, `ChallengeQuestion2`
- **`if / else if / else`**: Evaluate range conditions in order (e.g., temperature thresholds in `ChallengeQuestion1`).
- **`switch`**: Clean multi-branch selection (e.g., menu options in `Assignment1_3`, `Assignment2_1_2`).
- **`for` loop**: Best when you know the exact iteration count (`for (int i = 0; i < n; i++)`).
- **`while` loop**: Best when looping until a condition changes (e.g., keeping a menu alive or counting up to `maxAttempts = 3` in `ChallengeQuestion2`).
- **`break` vs `continue`**:
  - `break` exits the loop immediately.
  - `continue` skips the rest of the current iteration and jumps to the next one.

### 3. Methods
- **Projects:** `Assignment1_3`, `Assignment1_3_1`
- Break logic into reusable blocks (`static void Add(double a, double b)` or returning values like `static int Add(int a, int b)`).
- Expression-bodied methods: `static void Add(double a, double b) => Console.WriteLine(a + b);`

### 4. Arrays
- **Projects:** `Assignment1_3_2`, `Assignment1_3_3`, `Assignment2_4_1`
- Fixed-size, zero-indexed collections (`0` to `Length - 1`).
- **Declaration styles:**
  ```csharp
  int[] a = new int[3];                // Size first
  int[] b = new int[] { 50, 10, 40 };  // Explicit init
  string[] c = { "C#", "Cloud" };      // Shorthand
  ```
- **Key `Array` Properties & Methods:**
  - `.Length` (total items), `.Rank` (number of dimensions)
  - `Array.Sort(arr)`, `Array.Reverse(arr)`, `Array.IndexOf(arr, value)`, `Array.Clear(arr, startIndex, count)`

### 5. Structs vs. Classes & Encapsulation
- **Projects:** `Assignment1_4`, `Assignment1_4_1`, `Assignment1_4_2`
- **`struct`** (e.g., `Point`): **Value type** (stored on the stack/inline, copied by value). Great for small data bundles like coordinates (`X`, `Y`).
- **`class`** (e.g., `Student`): **Reference type** (allocated on the heap, variables hold a reference). Supports full inheritance and polymorphism.
- **Encapsulation (Private Fields + Public Properties):**
  Keep data members `private` and expose controlled access via `public` properties (`get` / `set`):
  ```csharp
  private int studentId;
  public int StudentId
  {
      get { return studentId; }
      set { studentId = value; }
  }
  ```

---

## Week 2 — Object-Oriented Programming & I/O (10975)

### 6. Inheritance & Polymorphism (Class Hierarchies)
- **Projects:** `Assignment2_1`, `Assignment2_1_1`
- **Inheritance (`:`)**: A derived (child) class inherits members from a base (parent) class (`class Dog : Pet`).
- **Constructor Chaining (`: base(...)`)**: Calls the parent class constructor to initialize inherited state.
- **Runtime Polymorphism (`virtual` + `override`)**:
  - Mark a base method `virtual` so derived classes can specialize it with `override`.
  - Storing `Beagle`, `WelshTerrier`, and `Boxer` in a `List<Pet>` lets `p.MakeSound()` dispatch to the right implementation at runtime.

### 7. Method Overloading (Compile-Time Polymorphism)
- **Projects:** `Assignment2_1`, `Assignment2_1_2`
- Multiple methods share the **same name** in the same class, differentiated by **parameter count** or **parameter types** (not return type alone).
  ```csharp
  public static int Add(int num1, int num2) => num1 + num2;
  public static decimal Add(decimal num1, decimal num2, decimal num3) => num1 + num2 + num3;
  public static float Multiply(float num1, float num2) => num1 * num2;
  public static float Multiply(float num1, float num2, float num3) => num1 * num2 * num3;
  ```
- **Static Methods (`public static`)**: Called directly on the class (`Maths.Add(2, 3)`) without creating an object instance.
- **Naming tip:** Avoid naming your class `Math` because it collides with `System.Math`.

### 8. Abstract Classes & Abstract Methods
- **Projects:** `Assignment2_2`
- **`abstract class Shape`**:
  - **Cannot** be instantiated directly (`new Shape()` is a compiler error).
  - Acts as a blueprint sharing common properties (`Id`, `Name`, `Color`) and enforcing a contract via `abstract` methods (`public abstract double CalculateArea();`).
- **Concrete Derived Classes (`Circle`, `Square`)**:
  - **Must** `override` every `abstract` method from the base class.
  - Circle area: $\pi r^2$ (`Math.PI * Radius * Radius`).
  - Square area: $\text{side}^2$ (`Side * Side`).

### 9. File I/O (`System.IO`)
- **Projects:** `Assignment2_3`, `Assignment2_3_1`
- Always wrap `StreamWriter` and `StreamReader` in a `using` block so file handles are automatically flushed and closed (even if an exception occurs):
  ```csharp
  using (StreamWriter writer = new StreamWriter(filePath))
  {
      writer.WriteLine("Name: Jordan Avery");
  }

  using (StreamReader reader = new StreamReader(filePath))
  {
      string? line;
      while ((line = reader.ReadLine()) != null)
      {
          Console.WriteLine(line);
      }
  }
  ```
- Wrap file operations in `try / catch` to handle permission or missing-file errors gracefully.

### 10. Standard Numeric Format Specifiers
- **Projects:** `Assignment2_3`, `Assignment2_3_2`, `ChallengeQuestion4`
- Format numbers cleanly inside interpolated strings (`$"{value:SPECIFIER}"`):
  | Specifier | Meaning | Example Input | Formatted Output |
  | :--- | :--- | :--- | :--- |
  | `:C` | Currency (local culture) | `85.5m` | `$85.50` |
  | `:P` | Percentage (multiplies by 100 and adds `%`) | `0.18m` | `18.00%` |
  | `:P0` / `:P1` | Percentage with 0 or 1 decimal place | `0.18m` | `18%` / `18.0%` |
  | `:F2` | Fixed-point with 2 decimal places | `78.5398` | `78.54` |
  | `:N0` | Number with thousands separators | `1250000` | `1,250,000` |

### 11. Nested Loops, Multi-Value Input Parsing & Computed Properties
- **Projects:** `ChallengeQuestion3`, `ChallengeQuestion4`
- **Nested `for` Loops (Pattern Printing):**
  Outer loop controls rows; inner loop controls how many characters print on each row:
  ```csharp
  for (int row = width; row >= 1; row--)
  {
      for (int col = 0; col < row; col++)
          Console.Write(number);
      Console.WriteLine();
  }
  ```
- **Parsing Multiple Values on One Line (`string.Split`):**
  ```csharp
  string[] parts = input.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
  ```
- **Computed (Read-Only) Properties:**
  Derive values dynamically from other properties so they never fall out of sync:
  ```csharp
  public double TotalMarks => PhysicsMarks + ChemistryMarks + ComputerApplicationMarks;
  public double Percentage => TotalMarks / 3.0;
  ```

---

## Week 3 — Programming in C# (20483)

### 12. String Mutability vs. StringBuilder (`System.Text.StringBuilder`)
- **Projects:** `Assignment3_1`, `Assignment3_1_1`
- **Microsoft Learn Reference:** [*How to concatenate strings in C#* & *StringBuilder Class (.NET API Browser)*](https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder)
- **`System.String` Immutability:**
  In C#, `string` is an immutable reference type. Every time you concatenate strings using the `+` or `+=` operator inside a loop, the CLR allocates an entirely **new string object** on the managed heap and copies all previous characters into it. For $N$ loop iterations, this results in $O(N^2)$ memory churn and triggers garbage collection (GC) pressure.
- **`System.Text.StringBuilder`:**
  Represents a mutable sequence of characters. It maintains an internal character array buffer that dynamically expands as needed:
  ```csharp
  StringBuilder sb = new StringBuilder();
  for (int i = 2; i < 100; i += 2)
  {
      if (sb.Length > 0)
          sb.Append(' ');
      sb.Append(i);
  }
  return sb.ToString();
  ```
  - Appends characters in amortized $O(1)$ time.
  - Generates zero intermediate string heap allocations during the loop.
  - Converts back to a standard string via `.ToString()` only once when completed.

### 13. Boolean Logic & Gregorian Leap Year Rules
- **Projects:** `Assignment3_1`, `Assignment3_1_2`
- **Microsoft Learn Reference:** [*DateTime.IsLeapYear Method* & *C# Boolean Logical Operators*](https://learn.microsoft.com/en-us/dotnet/api/system.datetime.isleapyear)
- **Algorithm Rules:**
  According to the Gregorian calendar:
  1. A year divisible by 4 is a leap year (`year % 4 == 0`).
  2. **Exception:** If divisible by 100, it is **not** a leap year (`year % 100 != 0`).
  3. **Exception to the Exception:** If divisible by 400, it **is** a leap year (`year % 400 == 0`).
- **C# Implementation:**
  ```csharp
  public static bool IfYearIsLeap(int year)
  {
      return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
  }
  ```
- **Operator Precedence & Short-Circuit Evaluation (`&&` and `||`):**
  Microsoft Learn highlights that C#'s conditional logical operators (`&&` and `||`) use **short-circuit evaluation**:
  - In `A && B`, if `A` evaluates to `false`, `B` is never evaluated.
  - In `A || B`, if `A` evaluates to `true`, `B` is never evaluated.

### 14. String Traversal & Character Inspection
- **Projects:** `Assignment3_1`, `Assignment3_1_3`
- **Microsoft Learn Reference:** [*Strings - C# Programming Guide* & *Char Struct*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/)
- **Strings as Read-Only Collections of Characters:**
  In C#, `string` implements `IEnumerable<char>`. You can inspect characters individually using an indexer (`str[i]`) or with a `foreach` loop:
  ```csharp
  int spaceCount = 0;
  foreach (char ch in str)
  {
      if (ch == ' ')
          spaceCount++;
  }
  ```
- **Performance Tip:** Iterating via `foreach (char ch in str)` avoids index calculations and checks character values directly without creating intermediate string tokens.

### 15. Array Mutation, Bounds Safety & Early Loop Exit (`break`)
- **Projects:** `Assignment3_1`, `Assignment3_1_4`
- **Microsoft Learn Reference:** [*Arrays - C# Programming Guide* & *Iteration statements - break statement*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements#the-break-statement)
- **Reference Semantics with Arrays:**
  When passing an array `int[] arr` to a method, the reference to the array on the heap is passed. Any element assignment `arr[i] = 0` mutates the underlying array elements directly in place.
- **Preventing `IndexOutOfRangeException`:**
  When inspecting adjacent elements (`arr[i]` and `arr[i + 1]`), the loop upper bound must be strictly less than `arr.Length - 1`:
  ```csharp
  for (int i = 0; i < arr.Length - 1; i++)
  {
      if (arr[i] == 1 && arr[i + 1] == 1)
      {
          arr[i] = 0;
          arr[i + 1] = 0;
          break; // Halts iteration immediately after the first occurrence
      }
  }
  ```
- **Early Exit (`break`):**
  The `break` statement terminates the closest enclosing iteration loop immediately, ensuring that subsequent pairs of consecutive ones remain untouched.

### 16. Multidimensional (2D) Arrays vs. Jagged Arrays (`int[,]` vs. `int[][]`)
- **Projects:** `Assignment3_2`, `Assignment3_2_1`
- **Microsoft Learn Reference:** [*Multidimensional Arrays - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/arrays/multidimensional-arrays) & [*Array.GetLength Method*](https://learn.microsoft.com/en-us/dotnet/api/system.array.getlength)
- **Rectangular Multidimensional Array (`int[,]`):**
  A 2D array in C# represents a fixed grid (matrix) where every row has the exact same number of columns:
  ```csharp
  int[,] matrix = {
      { 2, 3, 4 },
      { 1, 4, 6 }
  };
  ```
  - **Memory Layout:** Allocated as a single contiguous block of memory on the managed heap.
  - **Dimensions (Rank):** `matrix.Rank` is `2`.
  - **Querying Bounds:**
    - `matrix.Length`: Total element count across all dimensions ($2 \times 3 = 6$).
    - `matrix.GetLength(0)`: Number of rows (dimension index 0).
    - `matrix.GetLength(1)`: Number of columns (dimension index 1).
- **Row-Major Traversal:**
  Iterate using nested `for` loops where the outer loop traverses rows and the inner loop traverses columns:
  ```csharp
  for (int r = 0; r < matrix.GetLength(0); r++)
  {
      Console.Write("|");
      for (int c = 0; c < matrix.GetLength(1); c++)
      {
          Console.Write($" {matrix[r, c]} |");
      }
      Console.WriteLine();
  }
  ```
- **Difference from Jagged Arrays (`int[][]`):**
  - **2D Array (`int[,]`):** Rectangular; single heap allocation; accessed via `matrix[r, c]`.
  - **Jagged Array (`int[][]`):** "Array of arrays"; each inner array is an independent heap object with potentially different lengths; accessed via `jagged[r][c]`.

### 17. Matrix Arithmetic & Element-Wise Operations
- **Projects:** `Assignment3_2`, `Assignment3_2_2`
- **Microsoft Learn Reference:** [*Multidimensional Arrays - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/arrays/multidimensional-arrays) & [*Indexer operator [] - C# Reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/member-access-operators#indexer-operator-)
- **Matrix Addition Rules:**
  Two matrices $A$ and $B$ can be added if and only if they share identical dimensions ($M \times N$). The sum matrix $C = A + B$ is formed by adding elements at identical coordinates:
  $$C[i, j] = A[i, j] + B[i, j] \quad \text{for } 0 \le i < M, \, 0 \le j < N$$
- **C# Implementation:**
  ```csharp
  int[,] sum = new int[size, size];
  for (int i = 0; i < size; i++)
  {
      for (int j = 0; j < size; j++)
      {
          sum[i, j] = first[i, j] + second[i, j];
      }
  }
  ```
- **Performance & Cache Locality:**
  Because .NET stores 2D arrays in row-major order, traversing rows in the outer loop `i` and columns in the inner loop `j` accesses adjacent memory addresses sequentially, ensuring optimal CPU L1/L2 data cache utilization.

### 18. Operator Overloading
- **Projects:** `Assignment3_2`, `Assignment3_2_3`
- **Microsoft Learn Reference:** [*Operator overloading - C# reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/operator-overloading)
- **Concept & Syntax Rules:**
  - Operator overloading enables user-defined types (classes and structs) to customize the behavior of built-in C# operators (`+`, `-`, `*`, `==`, `<`, etc.).
  - **Declaration Signature:** An operator overload must always be declared as `public static`.
  - **Type Requirement:** At least one of the operator's parameters must be of the containing class or struct type.
  - **Return Type:** The return type does not have to be the containing type; it can be any valid C# type (e.g., returning `double` when calculating total or difference of geometric properties).
- **Example Implementation (Circle Area Operators):**
  ```csharp
  public class Circle
  {
      public double Radius { get; set; }
      public double Area => Math.PI * Radius * Radius;

      // Overloaded '+' operator: adds areas of two circles
      public static double operator +(Circle c1, Circle c2)
      {
          if (c1 == null || c2 == null) return 0;
          return c1.Area + c2.Area;
      }

      // Overloaded '-' operator: difference of areas
      public static double operator -(Circle c1, Circle c2)
      {
          if (c1 == null || c2 == null) return 0;
          return Math.Abs(c1.Area - c2.Area);
      }
  }
  ```
- **Operator Overloading Guidelines:**
  - Overloaded operators cannot change operator precedence or associativity rules defined by the C# language.
  - If comparison operators (`==` and `!=`, `<` and `>`) are overloaded, they must be overloaded in matching pairs.

### 19. Method Parameter Modifiers: `params` and `out`
- **Projects:** `Assignment3_2`, `Assignment3_2_4`
- **Microsoft Learn Reference:** [*params collection parameter modifier - C# reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/params) & [*out parameter modifier - C# reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/out-parameter-modifier)
- **The `params` Modifier (Variable-Length Argument Lists):**
  - Specifies that a method parameter can accept zero or more arguments of the given type, passed as a comma-separated argument list or as an existing array.
  - **Rules:**
    1. Only one `params` keyword is allowed in a method signature.
    2. It must be the **last** parameter in the parameter list.
    3. The parameter type must be a single-dimensional array (e.g., `params double[] numbers`).
- **The `out` Modifier (Definite Assignment & Output Arguments):**
  - Passes arguments by reference. Unlike standard value parameters, variables passed to `out` parameters do not need to be initialized before being passed into the method.
  - **Definite Assignment Rule:** The callee (called method) **must** assign a value to every `out` parameter on all possible code paths before returning.
  - Enables methods to return multiple pieces of data to the caller without creating custom wrapper classes or structs.
- **Example Implementation:**
  ```csharp
  public static void CalculateTotalAndAverage(out double total, out double average, params double[] numbers)
  {
      total = 0;
      if (numbers == null || numbers.Length == 0)
      {
          average = 0;
          return;
      }

      foreach (double num in numbers)
      {
          total += num;
      }
      average = total / numbers.Length;
  }

  // Invocation:
  CalculateTotalAndAverage(out double total, out double avg, 10, 15, 20, 30);
  ```

### 20. Array Searching Algorithms & Linear Search
- **Projects:** `Assignment3_2`, `Assignment3_2_5`
- **Microsoft Learn Reference:** [*Arrays - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/arrays/) & [*Array.IndexOf Method*](https://learn.microsoft.com/en-us/dotnet/api/system.array.indexof)
- **Linear Search Mechanics:**
  - Iterates sequentially from index $0$ to $\text{Length} - 1$ through the array, comparing each element with the target search item.
  - **Early Exit:** As soon as an element matches the target, the current index is returned immediately, terminating further iterations.
  - **Sentinel Value (`-1`):** In C# and computer science conventions, valid array indices are 0-based ($\ge 0$). Returning `-1` unambiguously signals that the search item does not exist in the collection.
- **Complexity Analysis:**
  - **Best Case:** $O(1)$ — Target is at index 0.
  - **Worst Case:** $O(N)$ — Target is at the very last index or not present at all.
  - **Average Case:** $O(N)$ — Target is found halfway through on average ($\approx N/2$ operations).
  - **Space Complexity:** $O(1)$ auxiliary space (operates in-place).
- **Example Implementation:**
  ```csharp
  public static int Search(int[] arr, int target)
  {
      if (arr == null) return -1;

      for (int i = 0; i < arr.Length; i++)
      {
          if (arr[i] == target)
          {
              return i; // Target found
          }
      }

      return -1; // Target not found
  }
  ```

### 21. Windows Forms Architecture & Common Controls
- **Projects:** `Assignment3_3`, `Assignment3_3_2`
- **Microsoft Learn Reference:** [*Windows Forms Overview*](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/) & [*Controls in Windows Forms*](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/)
- **Core Principles:**
  - **Event-Driven Architecture:** Windows Forms apps run an operating system message loop via `Application.Run(new Form1())`. The main thread must be decorated with `[STAThread]` (Single-Threaded Apartment) to interoperate with COM and native Windows subsystems.
  - **Form Lifecycle:** `Form.Load` fires when the form is first created in memory before it becomes visible, making it the ideal event for populating dropdowns and initializing data grids.
  - **Common Controls & Property Customization:**
    - `Form`: Top-level window container (`Text`, `StartPosition`, `MinimumSize`, `BackColor`).
    - `GroupBox`: Provides logical visual grouping and an accessible border/header around related input fields.
    - `TextBox`: Captures text input; properties like `PlaceholderText`, `Text`, `ReadOnly`.
    - `ComboBox`: Dropdown list selection; `DropDownStyle = ComboBoxStyle.DropDownList` prevents user entry of non-whitelisted items.
    - `Button`: Triggers user actions; styled with `FlatStyle = FlatStyle.Flat`, `BackColor`, `ForeColor`, `Cursor = Cursors.Hand`.
    - `StatusStrip` & `ToolStripStatusLabel`: Anchored to the bottom to convey real-time application state and user operation feedback.

### 22. C# Enumeration Types (`enum`) & UI Binding
- **Projects:** `Assignment3_3`, `Assignment3_3_2`
- **Microsoft Learn Reference:** [*Enumeration types - C# reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
- **Concept & Definition:**
  - An `enum` is a distinct value type defined by a set of named integral constants.
  - Improves code readability, maintainability, and prevents invalid inputs compared to "magic strings" or raw integers.
  ```csharp
  public enum MonthOfAdmission
  {
      January = 1,
      February = 2,
      March = 3,
      April = 4,
      May = 5,
      June = 6,
      July = 7,
      August = 8,
      September = 9,
      October = 10,
      November = 11,
      December = 12
  }
  ```
- **Populating a UI Control from an Enum:**
  In .NET, `Enum.GetValues<T>()` returns an array of all defined enum constants, which can be directly added to a `ComboBox`:
  ```csharp
  foreach (MonthOfAdmission month in Enum.GetValues<MonthOfAdmission>())
  {
      cmbMonth.Items.Add(month);
  }
  ```

### 23. Data Binding & DataGridView CRUD Operations
- **Projects:** `Assignment3_3`, `Assignment3_3_2`
- **Microsoft Learn Reference:** [*DataGridView Control Overview*](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/datagridview-control-overview-windows-forms) & [*BindingList<T> Class*](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.bindinglist-1)
- **`List<T>` vs. `BindingList<T>`:**
  - Standard `List<Student>` is a simple collection; it does **not** implement `IBindingList`. Modifying it (adding or deleting items) will not automatically refresh the bound `DataGridView`.
  - `BindingList<Student>` implements `IBindingList` and fires `ListChanged` events whenever items are added, removed, or changed. This provides automatic, two-way synchronization with the UI.
- **Data Binding Architecture:**
  ```csharp
  private readonly BindingList<Student> _students = new BindingList<Student>();
  private readonly BindingSource _bindingSource = new BindingSource();

  // Initialization:
  _bindingSource.DataSource = _students;
  dgvStudents.DataSource = _bindingSource;
  ```
- **CRUD Operations:**
  - **Create (Add):**
    ```csharp
    Student newStudent = new Student(studId, firstName, lastName, address, month, grade);
    _students.Add(newStudent); // DataGridView updates automatically
    ```
  - **Read (Display):**
    Columns in `DataGridView` map directly to `Student` properties via `DataPropertyName`:
    ```csharp
    dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
    {
        DataPropertyName = nameof(Student.FirstName),
        HeaderText = "First Name",
        Name = "colFirstName"
    });
    ```
  - **Delete (Remove):**
    ```csharp
    if (dgvStudents.CurrentRow?.DataBoundItem is Student selectedStudent)
    {
        _students.Remove(selectedStudent); // Removed from collection and grid
    }
    ```

### 24. Abstract Inheritance in Windows Forms & `List<T>` Grid Binding
- **Projects:** `Assignment3_4`
- **Microsoft Learn Reference:** [*Abstract and Sealed Classes and Class Members - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members), [*List\<T\> Class*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1), & [*BindingSource.ResetBindings Method*](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingsource.resetbindings)
- **Abstract Base Class (`Beverage`) -> Derived Class (`Coffee`):**
  - Marking `Beverage` as `abstract` establishes a shared contract for all drink types (common properties like `BeverageId`, `Name`, `Size`, `Price`, `IsHot`) while preventing direct instantiation (`new Beverage()` is invalid).
  - Derived classes like `Coffee : Beverage` inherit all non-private base properties, chain their constructor via `: base(...)`, add specialized properties (`Roast`, `Origin`, `MilkType`, `EspressoShots`, `IsDecaf`), and **must** implement every `abstract` member (`override Category`, `override GetDescription()`):
    ```csharp
    public abstract class Beverage
    {
        public int BeverageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public BeverageSize Size { get; set; }
        public decimal Price { get; set; }
        public bool IsHot { get; set; }

        public abstract string Category { get; }
        public abstract string GetDescription();
    }

    public class Coffee : Beverage
    {
        public RoastLevel Roast { get; set; }
        public string Origin { get; set; } = string.Empty;
        public override string Category => "Coffee";
        public override string GetDescription() => $"{Size} {Name} ({Roast} Roast) - {Price:C}";
    }
    ```
- **Using `List<T>` with `DataGridView` via `BindingSource.ResetBindings`:**
  - Because `List<T>` does not implement `IBindingList`, adding or removing elements from `_coffees` does not automatically emit change events to `DataGridView`.
  - Pairing `List<Coffee>` with a `BindingSource` and calling `_bindingSource.ResetBindings(false)` after any Add or Delete tells the grid to re-read the list items (`false` indicates data values changed, while the column schema stayed the same):
    ```csharp
    private readonly List<Coffee> _coffees = new List<Coffee>();
    private readonly BindingSource _bindingSource = new BindingSource();

    // After _coffees.Add(...) or _coffees.Remove(...):
    _bindingSource.ResetBindings(false);
    ```

---

## Week 4 — Programming in C# (20483)

### 25. `Dictionary<TKey, TValue>` Collections & Fast Key Lookup
- **Projects:** `Assignment4_1`
- **Microsoft Learn Reference:** [*Dictionary\<TKey, TValue\> Class*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2), [*Dictionary\<TKey, TValue\>.TryGetValue Method*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2.trygetvalue), & [*StringComparer.OrdinalIgnoreCase*](https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparer.ordinalignorecase)
- **Core Concept & Performance ($O(1)$ Lookup):**
  - `Dictionary<TKey, TValue>` stores **key-value pairs** backed by a hash table.
  - Looking up, adding, or removing an item by key (`person.FullName`) approaches **$O(1)$ average time complexity** regardless of collection size, compared to $O(N)$ linear scans in a `List<T>`.
  - **Key Uniqueness & Case-Insensitivity:**
    Every key in a dictionary must be unique. Passing `StringComparer.OrdinalIgnoreCase` into the constructor ensures `"fabian rollins"` and `"Fabian Rollins"` resolve cleanly to the same contact key without throwing duplicate-casing mismatches:
    ```csharp
    private readonly Dictionary<string, Person> _contacts =
        new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase);
    ```
- **Safe Lookups with `TryGetValue`:**
  - Directly indexing `_contacts[name]` throws a `KeyNotFoundException` if the key does not exist.
  - Using `TryGetValue(key, out value)` retrieves the `Person` object in a single hash lookup and returns `bool` (`true` if found, `false` if missing) without exceptions:
    ```csharp
    if (_contacts.TryGetValue(query, out Person? exactMatch))
    {
        // Found in O(1) time! Display exactMatch details
    }
    ```
- **Displaying `Dictionary` Values in a `DataGridView`:**
  - `DataGridView` expects an `IList` or `IListSource`, whereas `Dictionary<TKey, TValue>.Values` implements `ICollection<TValue>`.
  - Converting `_contacts.Values.ToList()` (or sorting with LINQ `OrderBy(...)`) and assigning it to `_bindingSource.DataSource` binds cleanly to the grid columns.

### 26. Multi-Form WinForms Navigation, LINQ Extremes & Text File Export
- **Projects:** `Assignment4_2`
- **Microsoft Learn Reference:** [*Form.ShowDialog Method*](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.showdialog), [*Enumerable.OrderByDescending Method*](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.orderbydescending), [*StreamWriter Class*](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamwriter), & [*SaveFileDialog Class*](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.savefiledialog)
- **Multi-Form Application Flow (`LoginForm` -> `TeacherDashboardForm`):**
  - `Application.Run(new LoginForm())` makes `LoginForm` the main message-loop form.
  - When authentication succeeds (`UserId == "Teacher"` and `Password == "Admin"`), call `Hide()` on the login form and open the second form modally via `using var dashboard = new TeacherDashboardForm(userId); dashboard.ShowDialog();`.
  - Check a public flag such as `dashboard.IsLoggedOut` after `ShowDialog()` returns so closing via the `X` cleanly shuts down the app (`Close()`), whereas clicking **Logout** returns safely to the sign-in screen (`Show()`).
- **Password Input Masking (`UseSystemPasswordChar`):**
  - Setting `txtPassword.UseSystemPasswordChar = true` renders OS-standard masked password dots (`••••`) while keeping underlying characters intact; toggling it with a `CheckBox` implements a safe "Show password" control.
- **Finding Highest GPA via LINQ & Exporting to `.txt`:**
  - Use `OrderByDescending` to rank students by GPA:
    ```csharp
    Student topStudent = _students.OrderByDescending(s => s.Gpa).ThenBy(s => s.StudentId).First();
    ```
  - Persist the details safely using `StreamWriter` wrapped in a `using` statement (optionally choosing custom paths with `SaveFileDialog`) so buffers flush and file handles release deterministically:
    ```csharp
    using (StreamWriter writer = new StreamWriter(filePath, append: false))
    {
        writer.WriteLine(topStudent.FormatTextReport());
    }
    ```

### 27. Programming to an Interface (`ICalculator` & `Math`) in Windows Forms
- **Projects:** `Assignment4_1_2`
- **Microsoft Learn Reference:** [*Interfaces - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces) & [*Delegates and Func<T1, T2, TResult>*](https://learn.microsoft.com/en-us/dotnet/api/system.func-3)
- **What Is an Interface?**
  - An `interface` defines a pure **contract** (method signatures, properties, events) with zero implementation state (no instance fields).
  - Any class (`Math : ICalculator`) implementing the interface **must** provide public implementations for every declared member:
    ```csharp
    public interface ICalculator
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
    }

    public class Math : ICalculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b) => b == 0 ? throw new DivideByZeroException() : a / b;
    }
    ```
- **Decoupling UI from Logic & Passing Methods via `Func<double, double, double>`:**
  - The WinForms `Form1` declares its dependency by the interface type (`private readonly ICalculator _calculator = new Assignment4_1_2.Math();`), meaning the UI depends on the *contract* rather than concrete internals.
  - Note: Naming a custom class `Math` works cleanly inside your namespace, just qualify `Assignment4_1_2.Math` if `System.Math` is also in scope.

### 28. Tiered Conditional Billing (`decimal`) & Array Frequency / Uniqueness
- **Projects:** `Assignment4_3`, `Assignment4_3_1`, `Assignment4_3_2`, `Assignment4_3_3`
- **Microsoft Learn Reference:** [*Floating-point numeric types (decimal) - C# reference*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types) & [*Dictionary<TKey, TValue> Class*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)
- **Tiered Slab Calculation (`Assignment4_3_1`):**
  - Use `decimal` (`1.20m`, `0.15m`) instead of `double` for billing and surcharges so currency math avoids binary floating-point rounding drift.
  - Evaluate mutually exclusive unit brackets sequentially from lowest to highest (`< 200`, `< 400`, `< 600`, `>= 600`), then apply the `15%` surcharge when `amountCharges > 400m`.
- **Counting Element Frequency & Finding Unique Items (`Assignment4_3_2`, `Assignment4_3_3`):**
  - Using a `Dictionary<int, int>` frequency map reduces counting from $O(N^2)$ nested loops down to **$O(N)$ linear time**:
    ```csharp
    var freq = new Dictionary<int, int>();
    foreach (int item in arr)
    {
        freq[item] = freq.TryGetValue(item, out int count) ? count + 1 : 1;
    }
    ```
  - **Frequency (`Assignment4_3_2`):** Iterate `foreach (var kvp in freq)` to print each distinct value and how many times it occurred.
  - **Unique Elements (`Assignment4_3_3`):** Elements occurring strictly once satisfy `freq[item] == 1`.

---

## Week 5 — Data Structures and Algorithms

### 29. Modulo Arithmetic, Digit Extraction & Half-Integer Palindromes
- **Projects:** `Assignment5_1`, `Assignment5_1_1`, `Assignment5_1_2`
- **Microsoft Learn Reference:** [*Arithmetic operators (C# reference) - Remainder operator `%`*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators#remainder-operator-) & [*Integer numeric types*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)
- **Modulo (`% 10`) & Integer Division (`/ 10`):**
  - `number % 10` isolates the rightmost base-10 digit; `number / 10` strips the rightmost digit off an integer.
  - Repeating this inside a `while (remaining > 0)` loop extracts every digit in $O(\log_{10} N)$ time and $O(1)$ space without allocating strings.
- **Integer Palindrome Without Strings (`Assignment5_1_1`):**
  - Negative numbers (`x < 0`) and multiples of 10 except 0 (`x % 10 == 0 && x != 0`) cannot be palindromes.
  - Reversing only the **second half** of `x` (`while (x > reversedHalf)`) avoids integer overflow completely:
    ```csharp
    int reversedHalf = 0;
    while (x > reversedHalf)
    {
        reversedHalf = (reversedHalf * 10) + (x % 10);
        x /= 10;
    }
    return x == reversedHalf || x == reversedHalf / 10; // Handles even & odd digit counts
    ```

### 30. `HashSet<T>` for $O(1)$ Duplicate Detection
- **Projects:** `Assignment5_1`, `Assignment5_1_3`
- **Microsoft Learn Reference:** [*HashSet\<T\> Class (.NET API)*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1) & [*HashSet\<T\>.Add Method*](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1.add)
- **Why `HashSet<int>` Beats Sorting or Nested Loops:**
  - Nested loops take $O(N^2)$ time; sorting takes $O(N \log N)$ and mutates array order.
  - `HashSet<int>.Add(num)` returns `bool`: `true` if inserted, `false` if already present — allowing a single $O(N)$ pass with immediate early return:
    ```csharp
    var seen = new HashSet<int>();
    foreach (int num in nums)
    {
        if (!seen.Add(num)) return true;
    }
    return false;
    ```

### 31. Reverse Two-Pointer String Scanning ($O(1)$ Space)
- **Projects:** `Assignment5_2`, `Assignment5_2_1`
- **Microsoft Learn Reference:** [*Strings - C# Programming Guide*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/)
- **Avoiding Unnecessary Allocations:**
  - Calling `s.Trim().Split(' ')` creates a trimmed copy of the string *plus* an array of word substrings ($O(N)$ extra heap memory).
  - Starting an index pointer at `s.Length - 1`, skipping trailing `' '` characters, and then counting non-space characters solves the problem in **$O(1)$ auxiliary space** and stops as soon as the last word finishes.

### 32. Recursion Fundamentals: Base Case, Head Recursion & Tail Recursion
- **Projects:** `Assignment5_2`, `Assignment5_2_2`, `Assignment5_2_3`, `Assignment5_2_4`
- **Microsoft Learn Reference:** [*Methods - C# Programming Guide (Recursive calls)*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/methods) & [*Strings and Char Case-Insensitive Comparison*](https://learn.microsoft.com/en-us/dotnet/api/system.char.toupperinvariant)
- **Anatomy of Every Recursive Method:**
  1. **Base Case:** Condition that stops recursion (without it, frames overflow the call stack causing `StackOverflowException`).
  2. **Recursive Case:** Reduces the problem toward the base case (e.g., `n - 1` or `(left + 1, right - 1)`).
- **Execution Order (Stack Unwinding vs. Immediate Print):**
  - **Head Recursion (`1..n` in `Assignment5_2_2`):** Recurse *before* printing (`PrintNaturalAscending(n - 1)` then `Console.Write(n)`). Output occurs as the call stack unwinds from `1` up to `n`.
  - **Tail Recursion (`n..1` in `Assignment5_2_3`):** Print *before* recursing (`Console.Write(n)` then `PrintNaturalDescending(n - 1)`). Output prints immediately on the way down from `n` to `1`.
- **Recursive Palindrome (`Assignment5_2_4`):**
  - Compares outer characters `s[left]` and `s[right]`:
    ```csharp
    if (left >= right) return true;
    if (char.ToUpperInvariant(s[left]) != char.ToUpperInvariant(s[right])) return false;
    return IsPalindromeRecursive(s, left + 1, right - 1);
    ```

---

## Interview & Exam Quick-Check Questions (Weeks 1–5)
1. **Struct vs. Class:** What's the difference? *(Value type on stack vs. reference type on heap; structs don't support class inheritance.)*
2. **Overloading vs. Overriding:** What's the difference? *(Overloading = same name, different signature, resolved at compile time; Overriding = derived class replaces `virtual`/`abstract` base method, resolved at runtime.)*
3. **Why use `decimal` instead of `double` for money?** *(`decimal` uses base-10 floating point, avoiding binary rounding errors in financial calculations.)*
4. **Why wrap `StreamWriter`/`StreamReader` in `using`?** *(Ensures `Dispose()` is called automatically to flush buffers and release OS file locks.)*
5. **Can you instantiate an `abstract` class?** *(No — you must inherit from it in a concrete class and implement all `abstract` members.)*
6. **Why is `StringBuilder` faster than string concatenation in loops?** *(String is immutable, so concatenation creates a new heap object on every step. `StringBuilder` uses a mutable character buffer and expands in-place without reallocation.)*
7. **What is short-circuit evaluation in C#?** *(`&&` and `||` stop evaluating right-hand operands as soon as the outcome is guaranteed: `false && ...` skips right, `true || ...` skips right.)*
8. **Why does modifying an array inside a method change the caller's array?** *(Arrays are reference types stored on the heap; the method receives a copy of the reference pointing to the same underlying array memory.)*
9. **What is the difference between `arr.Length` and `arr.GetLength(0)` on a 2D array?** *(`arr.Length` returns the total number of elements across all dimensions; `arr.GetLength(0)` returns the number of rows in the first dimension.)*
10. **What is operator overloading and what are the syntax rules in C#?** *(Overloading allows custom classes/structs to define behavior for operators like `+` and `-`. Must be declared `public static`, and at least one operand must be of the declaring type.)*
11. **What are the rules and constraints when using the `params` keyword?** *(Only one `params` parameter is allowed per method, it must be the last parameter, and it must be a single-dimensional array.)*
12. **How does an `out` parameter differ from a `ref` parameter?** *(`out` parameters do not need to be initialized by the caller prior to passing, but the called method is required under definite assignment rules to set a value before returning. `ref` parameters require caller initialization.)*
13. **What is the time complexity of linear search, and why does `Search` return `-1` if not found?** *(Time complexity is $O(N)$ in the worst/average case. `-1` is used as a sentinel value because valid 0-based array indices are $\ge 0$.)*
14. **Why should you use `BindingList<T>` instead of `List<T>` when binding data to a `DataGridView`?** *(`BindingList<T>` implements `IBindingList`, firing change notifications so the grid automatically updates when items are added or removed, whereas `List<T>` requires manual grid refreshes.)*
15. **What is the purpose of `[STAThread]` on a Windows Forms `Main` entry point?** *(It sets the threading model to Single-Threaded Apartment, which is required for Windows message dispatching, COM interop, clipboard access, and native dialogs like file pickers.)*
16. **How do you populate a Windows Forms `ComboBox` with all values from an `enum`?** *(By iterating over `Enum.GetValues<MyEnum>()` or `Enum.GetValues(typeof(MyEnum))` and calling `comboBox.Items.Add(val)`.)*
17. **What property links a `DataGridView` column to a specific property of a model object?** *(`DataPropertyName` must match the public property name on the bound model class.)*
18. **How can `DataGridView` display updates when bound to a standard `List<T>` instead of `BindingList<T>`?** *(Bind the `List<T>` through a `BindingSource` and call `_bindingSource.ResetBindings(false)` after adding or removing items so the grid re-reads the list.)*
19. **Why declare `Beverage` as `abstract` while `Coffee` is a concrete class?** *(`Beverage` defines shared properties and enforces abstract contracts like `GetDescription()`, while preventing anyone from instantiating a generic non-specific beverage directly.)*
20. **What does `: base(...)` do in the `Coffee` constructor?** *(Constructor chaining: it invokes the `Beverage` base class constructor to initialize inherited base properties before `Coffee` initializes its own properties.)*
21. **Why use `Dictionary<string, Person>` instead of `List<Person>` for a phone book search?** *(`Dictionary` uses a hash table for $O(1)$ average-time key lookup by name, whereas searching an unsorted `List<Person>` requires an $O(N)$ linear scan.)*
22. **Why should you prefer `dictionary.TryGetValue(key, out value)` over `dictionary[key]`?** *(`dictionary[key]` throws `KeyNotFoundException` if missing, whereas `TryGetValue` safely returns `false` and performs only one hash lookup instead of `ContainsKey` + indexer doing two.)*
23. **How do you make string keys in a `Dictionary<string, Person>` case-insensitive?** *(Pass `StringComparer.OrdinalIgnoreCase` into the `Dictionary` constructor.)*
24. **Why should a `LoginForm` use `Hide()` + `dashboard.ShowDialog()` instead of just `Close()` when opening a second form?** *(Because `Application.Run(new LoginForm())` exits the entire application thread as soon as the startup `LoginForm` closes; hiding it keeps the app alive until the dashboard exits or logs out.)*
25. **Why set `UseSystemPasswordChar = true` instead of `PasswordChar = '*'` on modern Windows Forms login boxes?** *(`UseSystemPasswordChar` delegates masking to the native OS edit control theme (`●`), preventing copy/paste leaks and ensuring consistent accessibility behavior.)*
26. **What is the difference between an `interface` and an `abstract class` in C#?** *(A class can implement multiple interfaces but inherit from only one abstract base class; abstract classes can hold instance fields and constructors, whereas interfaces define pure behavioral contracts.)*
27. **Why use `Dictionary<int, int>` to count array element frequencies instead of nested `for` loops?** *(A dictionary frequency map runs in $O(N)$ linear time with a single pass over the array, compared to $O(N^2)$ for nested loops.)*
28. **Why should electricity bills and financial surcharges use `decimal` instead of `double`?** *(`decimal` uses base-10 arithmetic, preventing binary floating-point rounding inaccuracies in cents and percentage calculations.)*
29. **How can you check if an integer is a palindrome without converting it to a `string`?** *(Reject negatives and trailing-zero non-zero numbers; reverse only half the digits via `% 10` and `/ 10` while `x > reversedHalf`, then compare `x == reversedHalf || x == reversedHalf / 10`.)*
30. **Why does `HashSet<T>.Add(item)` simplify duplicate detection?** *(`Add` returns `false` if the element is already in the hash set, letting you detect duplicates in $O(1)$ average lookup time per element without calling `Contains` first.)*
31. **What happens if a recursive method is missing or never reaches its base case?** *(Each call pushes a new stack frame onto the thread call stack until memory is exhausted, throwing an unrecoverable `StackOverflowException`.)*
32. **What determines whether a recursive printer outputs `1..n` vs. `n..1`?** *(Order of work relative to the recursive call: recursing *before* printing (`1..n`) prints during stack unwinding; printing *before* recursing (`n..1`) prints on descent.)*

---

## Full Cohort Syllabus, Schedule & Learning Path

For the complete 18-week **MSSA CCAD24** curriculum guide, current Educate 360 progress tracker (Sections `01–22`), DSA-through-Capstone learning path, certification roadmap (`AZ-900` / `AI-900` / `AI-901T00`), and Professional Development plan, see:

- [`MSSA_CCAD24_COMPLETE_GUIDE.md`](MSSA_CCAD24_COMPLETE_GUIDE.md) *(synced with [`c:\Users\Administrator\.openclaw\workspace\guides\MSSA_CCAD24_COMPLETE_GUIDE.md`](file:///c:/Users/Administrator/.openclaw/workspace/guides/MSSA_CCAD24_COMPLETE_GUIDE.md))*
