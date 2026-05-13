# ADO.NET Masterclass: C# & SQL Server Integration

A comprehensive practical guide to mastering database connectivity in **C#** using the **.NET Framework** and console application. This repository demonstrates the core principles of **ADO.NET**, focusing on both Connected and Disconnected architectures, performance optimization, and secure coding practices.

## 🛠 Tools & Technologies
*   **Language:** C#
*   **Framework:** .NET Framework
*   **IDE:** Visual Studio 2022
*   **UI:** Console Application (CLI)
*   **Database:** Microsoft SQL Server
*   **Data Provider:** System.Data.SqlClient

---

## 🚀 Key Learning Modules

### 1. The Connected Architecture
Focuses on maintaining an active connection to the data source for high-performance operations.

*   **SqlConnection:** Managing database connections and understanding Connection Strings.
*   **SqlCommand:** Executing SQL queries using specialized methods:
    *   `ExecuteReader`: For fast, forward-only data retrieval.
    *   `ExecuteNonQuery`: For Insert, Update, and Delete operations.
    *   `ExecuteScalar`: For retrieving a single value (e.g., `COUNT(*)`) or handling **Identity** columns.
*   **Identity Handling:** Utilizing `SELECT SCOPE_IDENTITY();` with `ExecuteScalar` to retrieve the ID of the newly created row immediately.
*   **SqlDataReader:** Optimized for speed and low memory footprint. It reads data without loading the entire result set into RAM, preventing application "freezing" or high memory usage.

### 2. Security & Best Practices
*   **SQL Injection Prevention:** Using **SqlParameters** instead of string concatenation to sanitize inputs.
*   **Null Handling:** Implementing `DBNull.Value` checks to handle database nulls gracefully.
*   **Resource Management:** 
    *   **Try-Catch-Finally:** Ensuring connections are explicitly closed and objects are disposed of in the `finally` block to prevent memory leaks.
    *   **Using Statement:** Utilizing the `using` block for cleaner code and automatic disposal of objects.

### 3. The Disconnected Architecture
Working with data in-memory without maintaining a constant connection.

*   **DataTable:** A C# representation of a database table.
    *   Adding columns and rows programmatically.
    *   **DataView:** Leveraging `DefaultView` for advanced filtering and sorting of data on the C# side without re-querying the database.
*   **DataSet:** An in-memory cache of data that mimics a full SQL database, including multiple tables, relationships and primary keys..
*   **SqlDataAdapter:** The "Bridge" between the database and the DataSet, using `.Fill()` to retrieve data and `.Update()` to persist changes back to SQL Server.

---

## 📊 Performance Comparison

| Feature | SqlDataReader (Connected) | DataSet (Disconnected) |
| :--- | :--- | :--- |
| **Speed** | 🚀 Extremely Fast | 🐢 Slower (High Overhead) |
| **Memory** | 📉 Minimal (Row by Row) | 📈 High (Full Load in RAM) |
| **Scalability** | Ideal for large datasets | Ideal for complex offline manipulation |
| **Status** | Requires open connection | Works offline after initial fill |

> [!IMPORTANT]
> **Performance Note:** This project highlights that while the `DataSet` is versatile, it should be used sparingly. The `SqlDataReader` is significantly faster and more efficient for most data-reading scenarios. SqlDataReader is the preferred choice for performance-critical applications due to its minimal footprint..

---
## ⚠️ Important Note
All operations take place on a database containing two tables: The Countries table has two columns: ID and CountryName. The Contacts table has seven columns: ID, FirstName, LastName, Email, Phone, Address, and CountryID.

---

## 👤 About the Author

**Ebrahim Hasan**
A passionate Software Developer with a solid foundation in Computer Science. My journey started with learning the basics of the C++ language (Functional programming), then mastering **Algorithms, Object Oriented Programming and Data Structures** in C++, then learning C#, .NET and SQL Server Database, which paved the way for building complex systems using **C# and .NET**.

* **Expertise:** Desktop Applications (WinForms), SQL Server Database Design, and Logic Automation.
* **Key Projects:** Driver License Management System, Code Generator Tool.
* **Current Goal:** Transitioning into Web Full-stack Development (C#/.NET Backend).

---
📫 **Connect with me:**
* 📧 **Email:** [ebrahim.hasan.dev@gmail.com](mailto:ebrahim.hasan.dev@gmail.com)
* 💼 **LinkedIn:** [Your Profile Name](https://linkedin.com/in/ebrahim-hasan-dev)
