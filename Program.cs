using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.AccessControl;
using System.Threading;
using System.Xml.Linq;



namespace Learn_ADO_DotNet
{
    internal class Program
    {
        // This connection string contains a test password, not the real one, as it was changed after the project was completed.

        // The best practice here is to use the Windows Authentication method,
        // or to use the Environment Variables method with the dotenv.net library to read variables from the .env text file and
        // write the name of this file inside the .gitignore file so that it is not uploaded to GitHub.



        static string _ConnectionString = "Server=.;DataBase=ContactsDB;User Id=sa;Password=123456;";
        //static string _ConnectionString = "Server=.;DataBase=ContactsDB_3_TierArchitecture;User Id=sa;Password=123456;";

        // فقط authentication server هذة تعتمد على
        //static string _ConnectionString2 = "Server=.;Database=ContactsDB;Integrated Security=True";

        static void PrintAllContacts()
        {
            SqlConnection connection = null;

            SqlCommand cmd = null;

            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select * from [contacts];";

                cmd = new SqlCommand(Query, connection);

                connection.Open();
                
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    string FirstName = reader["FirstName"] as string ?? "Null";
                    string LastName = reader["LastName"] as string ?? "Null";
                    string Email = reader["Email"] as string ?? "Null";
                    string Phone = reader["Phone"] as string ?? "Null";
                    string Address = reader["Address"] as string ?? "Null";
                    int CountyID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                    Console.WriteLine($"ID: {ID}");
                    Console.WriteLine($"FirstName: {FirstName}");
                    Console.WriteLine($"LastName: {LastName}");
                    Console.WriteLine($"Email: {Email}");
                    Console.WriteLine($"Phone: {Phone}");
                    Console.WriteLine($"Address: {Address}");
                    Console.WriteLine($"CountyID: {CountyID}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void PrintAllContacts_Using()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    string Query = "select * from contacts";

                    using (SqlCommand cmd = new SqlCommand(Query, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                                string FirstName = reader["FirstName"] as string ?? "Null";
                                string LastName = reader["LastName"] as string ?? "Null";
                                string Email = reader["Email"] as string ?? "Null";
                                string Phone = reader["Phone"] as string ?? "Null";
                                string Address = reader["Address"] as string ?? "Null";
                                int CountyID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                                Console.WriteLine($"ID: {ID}");
                                Console.WriteLine($"FirstName: {FirstName}");
                                Console.WriteLine($"LastName: {LastName}");
                                Console.WriteLine($"Email: {Email}");
                                Console.WriteLine($"Phone: {Phone}");
                                Console.WriteLine($"Address: {Address}");
                                Console.WriteLine($"CountyID: {CountyID}\n");
                            }
                        }
                    }
                }
            }
            catch( Exception ex )
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
        }


        static string GetAllVehicles_Review(string body, int id = 1)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            string Con = "Server=.;DataBase=VehicleMakesDB;User Id=sa;Password=123456;";

            string st = "Null";

            try
            {
                connection = new SqlConnection(Con);

                connection.Open();

                //string Query = "select * from [Bodies] where [BodyName] = @BN and [BodyID] = @BI";
                //string Query = $"select * from [Bodies] where BodyName = '{body}' and BodyID = '{id}';";
                //string Query = "select * from [Bodies] where [BodyName] like @BN";
                string Query = "select [BodyName] from [Bodies] where [BodyName] = @BN and [BodyID] = @BI";

                cmd = new SqlCommand(Query, connection);
                //cmd.Parameters.AddWithValue("@BN", body + "%");
                cmd.Parameters.AddWithValue("@BN", body);
                cmd.Parameters.AddWithValue("@BI", id);

                //reader = cmd.ExecuteReader();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    st = result.ToString();
                }

                //while(reader.Read())
                //{
                //    int ID = reader["BodyID"] != DBNull.Value ? (int)reader["BodyID"] : 0;
                //    string BodyName = reader["BodyName"] as string ?? "Null";

                //    Console.WriteLine($"ID: {ID}");
                //    Console.WriteLine($"Body Name: {BodyName}\n");
                //}
            }
            catch( Exception ex)
            {
                Console.WriteLine($"Eroor: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }

            return st;
        }

        static void PrintAllContactsWithParameters(string firstName, int countryID)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select * from [contacts] where [FirstName] = @FN and [CountryID] = @CI;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@FN", firstName);
                cmd.Parameters.AddWithValue("@CI", countryID);

                connection.Open();

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    string FirstName = reader["FirstName"] as string ?? "Null";
                    string LastName = reader["LastName"] as string ?? "Null";
                    string Email = reader["Email"] as string ?? "Null";
                    string Phone = reader["Phone"] as string ?? "Null";
                    string Address = reader["Address"] as string ?? "Null";
                    int CountryID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                    Console.WriteLine($"ID: {ID}");
                    Console.WriteLine($"FirstName: {FirstName}");
                    Console.WriteLine($"LastName: {LastName}");
                    Console.WriteLine($"Email: {Email}");
                    Console.WriteLine($"Phone: {Phone}");
                    Console.WriteLine($"Address: {Address}");
                    Console.WriteLine($"CountyID: {CountryID}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void PrintAllContactsWithParameterStartWith(string StartWith)
        {
            SqlConnection connection = null;

            SqlCommand cmd = null;

            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select * from [contacts] where [FirstName] like @SW;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@SW", StartWith + "%");

                connection.Open();

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    string FirstName = reader["FirstName"] as string ?? "Null";
                    string LastName = reader["LastName"] as string ?? "Null";
                    string Email = reader["Email"] as string ?? "Null";
                    string Phone = reader["Phone"] as string ?? "Null";
                    string Address = reader["Address"] as string ?? "Null";
                    int CountyID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                    Console.WriteLine($"ID: {ID}");
                    Console.WriteLine($"FirstName: {FirstName}");
                    Console.WriteLine($"LastName: {LastName}");
                    Console.WriteLine($"Email: {Email}");
                    Console.WriteLine($"Phone: {Phone}");
                    Console.WriteLine($"Address: {Address}");
                    Console.WriteLine($"CountyID: {CountyID}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void PrintAllContactsWithParameterEndWith(string EndWith)
        {
            SqlConnection connection = null;

            SqlCommand cmd = null;

            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select * from [contacts] where [FirstName] like @EW;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@EW", "%" + EndWith);

                connection.Open();

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    string FirstName = reader["FirstName"] as string ?? "Null";
                    string LastName = reader["LastName"] as string ?? "Null";
                    string Email = reader["Email"] as string ?? "Null";
                    string Phone = reader["Phone"] as string ?? "Null";
                    string Address = reader["Address"] as string ?? "Null";
                    int CountyID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                    Console.WriteLine($"ID: {ID}");
                    Console.WriteLine($"FirstName: {FirstName}");
                    Console.WriteLine($"LastName: {LastName}");
                    Console.WriteLine($"Email: {Email}");
                    Console.WriteLine($"Phone: {Phone}");
                    Console.WriteLine($"Address: {Address}");
                    Console.WriteLine($"CountyID: {CountyID}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void PrintAllContactsWithParameterContains(string Contains)
        {
            SqlConnection connection = null;

            SqlCommand cmd = null;

            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select * from [contacts] where [FirstName] like @C;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@C", "%" + Contains + "%");

                connection.Open();

                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    string FirstName = reader["FirstName"] as string ?? "Null";
                    string LastName = reader["LastName"] as string ?? "Null";
                    string Email = reader["Email"] as string ?? "Null";
                    string Phone = reader["Phone"] as string ?? "Null";
                    string Address = reader["Address"] as string ?? "Null";
                    int CountyID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;

                    Console.WriteLine($"ID: {ID}");
                    Console.WriteLine($"FirstName: {FirstName}");
                    Console.WriteLine($"LastName: {LastName}");
                    Console.WriteLine($"Email: {Email}");
                    Console.WriteLine($"Phone: {Phone}");
                    Console.WriteLine($"Address: {Address}");
                    Console.WriteLine($"CountyID: {CountyID}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static string GetSingleValueWithParameter(int ContactID)
        {
            string str = "Null";

            SqlConnection connection = null;

            SqlCommand cmd = null;

            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                string Query = "select [FirstName] from [contacts] where [ContactID] = @CI;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@CI", ContactID);

                connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    str = result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }

            return str;
        }

        struct ContactInfo
        {
            public int ID {  get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public int CountryID { get; set; }
        }

        static bool FindSingleContactByID(int ID, ref ContactInfo contactInfo)
        {
            bool IsFind = false;

            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = "select * from [Contacts] where ContactID = @CI";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@CI", ID);

                reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    IsFind = true;

                    contactInfo.ID = reader["ContactID"] != DBNull.Value ? (int)reader["ContactID"] : 0;
                    contactInfo.FirstName = reader["FirstName"] as string ?? "Null";
                    contactInfo.LastName = reader["LastName"] as string ?? "Null";
                    contactInfo.Email = reader["Email"] as string ?? "Null";
                    contactInfo.Phone = reader["Phone"] as string ?? "Null";
                    contactInfo.Address = reader["Address"] as string ?? "Null";
                    contactInfo.CountryID = reader["CountryID"] != DBNull.Value ? (int)reader["CountryID"] : 0;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Eroor: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }

            return IsFind;
        }
        static void PrintSingleContact(ContactInfo contactInfo)
        {
            Console.WriteLine($"ID: {contactInfo.ID}");
            Console.WriteLine($"FirstName: {contactInfo.FirstName}");
            Console.WriteLine($"LastName: {contactInfo.LastName}");
            Console.WriteLine($"Email: {contactInfo.Email}");
            Console.WriteLine($"Phone: {contactInfo.Phone}");
            Console.WriteLine($"Address: {contactInfo.Address}");
            Console.WriteLine($"CountyID: {contactInfo.CountryID}\n");
        }

        static void AddNewContact(ContactInfo contactInfo)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = @"insert into [Contacts] ([FirstName], [LastName], [Email], [Phone], [Address], [CountryID]) 
                                values (@FN, @LN, @EM, @PH, @AD, @CI);";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@FN", contactInfo.FirstName);
                cmd.Parameters.AddWithValue("@LN", contactInfo.LastName);
                cmd.Parameters.AddWithValue("@EM", contactInfo.Email);
                cmd.Parameters.AddWithValue("@PH", contactInfo.Phone);
                cmd.Parameters.AddWithValue("@AD", contactInfo.Address);
                cmd.Parameters.AddWithValue("@CI", contactInfo.CountryID);

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContact Added Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Added");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void AddNewContactAndGetAutoID(ContactInfo contactInfo)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = @"insert into [Contacts] ([FirstName], [LastName], [Email], [Phone], [Address], [CountryID]) 
                                values (@FN, @LN, @EM, @PH, @AD, @CI);
                                select Scope_Identity();";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@FN", contactInfo.FirstName);
                cmd.Parameters.AddWithValue("@LN", contactInfo.LastName);
                cmd.Parameters.AddWithValue("@EM", contactInfo.Email);
                cmd.Parameters.AddWithValue("@PH", contactInfo.Phone);
                cmd.Parameters.AddWithValue("@AD", contactInfo.Address);
                cmd.Parameters.AddWithValue("@CI", contactInfo.CountryID);

                object AutoID = cmd.ExecuteScalar();

                if (AutoID != null && int.TryParse(AutoID.ToString(), out int result))
                {
                    Console.WriteLine($"This Auto ID: {result}.\nContact Added Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Added");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void UpdateContactFirstName(string firstName)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = @"update [Contacts] set [FirstName] = @FN where [ContactID] = 6;";
                               

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@FN", firstName);

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContact Updated Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Updated");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void DeleteContactByFirstName(string firstName)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = @"delete from [Contacts] where [FirstName] = @FN;";
                //string Query = @"delete [Contacts] where [FirstName] = @FN;";

                cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue("@FN", firstName);

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContact Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Deleted");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void DeleteManyContactsByID_Safty(int[] arr)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = "";
                
                for (int i = 0; i < arr.Length; i++)
                {
                    Query += $"delete from [Contacts2] where [ContactID] = @CI{arr[i]};\n";
                }

                cmd = new SqlCommand(Query, connection);

                for (int i = 0; i < arr.Length; i++)
                {
                    cmd.Parameters.AddWithValue($"@CI{arr[i]}", arr[i]);
                }

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContacts Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Deleted");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void DeleteManyContactsByID_UseInStatement_Safty(int[] arr)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string[] Parameters = arr.Select(id => "@CI" + id).ToArray();

                string Query = $"delete from [Contacts2] where [ContactID] in ({string.Join(",", Parameters)});";

                cmd = new SqlCommand(Query, connection);

                for (int i = 0; i < arr.Length; i++)
                {
                    cmd.Parameters.AddWithValue(Parameters[i], arr[i]);
                }

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContacts Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Deleted");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }
        static void DeleteManyContactsByID_UseInStatement_Daneger(string ManyIDAsString)
        {
            SqlConnection connection = null;
            SqlCommand cmd = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(_ConnectionString);

                connection.Open();

                string Query = $"delete from [Contacts2] where [ContactID] in ({ManyIDAsString});";

                cmd = new SqlCommand(Query, connection);

                int NumberOfRowsAffected = cmd.ExecuteNonQuery();

                if (NumberOfRowsAffected > 0)
                {
                    Console.WriteLine($"{NumberOfRowsAffected} Row(s) Affected.\nContacts Deleted Successfully.");
                }
                else
                {
                    Console.WriteLine("Erorr Contact not Deleted");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader.Dispose();
                }

                if (cmd != null)
                    cmd.Dispose();

                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        static void PracticeOnDataTable()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID", typeof(int)).AutoIncrement = true;
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("Country", typeof(string));
            dataTable.Columns.Add("Salary", typeof(float));
            dataTable.Columns.Add("Date", typeof(DateTime)).AllowDBNull = false;

            dataTable.Rows.Add(null, "Ahmed", "Egypt", 5000, DateTime.Now);
            dataTable.Rows.Add(new object[] { null, "Ali", "Egypt", 4000, DateTime.Now });
            dataTable.Rows.Add(null, "Sara", "Egypt", 3000, DateTime.Now);
            dataTable.Rows.Add(null, "Hany", "Moroco", 2000, DateTime.Now);
            dataTable.Rows.Add(null, "Tamer", "Germany", 6000, DateTime.Now);
            dataTable.Rows.Add(null, "Ebrahim", "Jorden", 7000, DateTime.Now);

            //DataRow Row1 = dataTable.NewRow();

            //Row1["Name"] = "Ali";
            //Row1["Country"] = "Germany";
            //Row1["Salary"] = 5000;
            //Row1["Date"] = DateTime.Now;

            //dataTable.Rows.Add(Row1);

            //DataRow Row2 = dataTable.NewRow();
            //Row2["Name"] = "Ahmed";
            //Row2["Country"] = "Egypt";
            //Row2["Salary"] = 3000;
            //Row2["Date"] = DateTime.Now;

            //dataTable.Rows.Add(Row2);

            //DataRow Row3 = dataTable.NewRow();
            //Row3["Name"] = "Sara";
            //Row3["Country"] = "Jorden";
            //Row3["Salary"] = 6000;
            //Row3["Date"] = DateTime.Now;

            //dataTable.Rows.Add(Row3);

            //dataTable.Rows.Add("Ahmed", "Egypt", 5000, DateTime.Now);
            ////dataTable.Rows.Add(new object[] {"Ali", "Egypt", 4000, DateTime.Now });
            //dataTable.Rows.Add("Sara", "Egypt", 3000, DateTime.Now);
            //dataTable.Rows.Add("Hany", "Egypt", 2000, DateTime.Now);
            //dataTable.Rows.Add("Tamer", "Egypt", 6000, DateTime.Now);
            //dataTable.Rows.Add("Ebrahim", "Egypt", 7000, DateTime.Now);

            //for (int i = 0; i < dataTable.Rows.Count; i++)
            //{
            //    Console.Write($"ID: {dataTable.Rows[i][0]}".PadRight(10));
            //    Console.Write($"Name: {dataTable.Rows[i][1]}".PadRight(20));
            //    Console.Write($"Country: {dataTable.Rows[i][2]}".PadRight(20));
            //    Console.Write($"Salary: {dataTable.Rows[i][3]}".PadRight(20));
            //    Console.Write($"Date: {dataTable.Rows[i][4]}".PadRight(40));
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n");

            //for (int i = 0; i < dataTable.Rows.Count; i++)
            //{
            //    Console.Write($"ID: {dataTable.Rows[i]["ID"]}".PadRight(10));
            //    Console.Write($"Name: {dataTable.Rows[i]["Name"]}".PadRight(20));
            //    Console.Write($"Country: {dataTable.Rows[i]["Country"]}".PadRight(20));
            //    Console.Write($"Salary: {dataTable.Rows[i]["Salary"]}".PadRight(20));
            //    Console.Write($"Date: {dataTable.Rows[i]["Date"]}".PadRight(40));
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n");

            //foreach (DataRow row in dataTable.Rows)
            //{
            //    Console.Write($"ID: {row["ID"]}".PadRight(10));
            //    Console.Write($"Name: {row["Name"]}".PadRight(20));
            //    Console.Write($"Country: {row["Country"]}".PadRight(20));
            //    Console.Write($"Salary: {row["Salary"]}".PadRight(20));
            //    Console.Write($"Date: {row["Date"]}".PadRight(40));
            //    Console.WriteLine();
            //}

            //Console.WriteLine("\n");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row[0]}".PadRight(10));
                Console.Write($"Name: {row[1]}".PadRight(20));
                Console.Write($"Country: {row[2]}".PadRight(20));
                Console.Write($"Salary: {row[3]}".PadRight(20));
                Console.Write($"Date: {row[4]}".PadRight(40));
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            // ===================================

            int Count = (int)dataTable.Rows.Count;
            float Sum = (float)dataTable.Compute("Sum(Salary)", "");
            float Avg = (float)dataTable.Compute("Avg(Salary)", "");
            float Min = (float)dataTable.Compute("Min(Salary)", "");
            float Max = (float)dataTable.Compute("Max(Salary)", "");

            Console.WriteLine($"Count: {Count}");
            Console.WriteLine($"Sum: {Sum}");
            Console.WriteLine($"Avg: {Avg}");
            Console.WriteLine($"Min: {Min}");
            Console.WriteLine($"Max: {Max}\n");

            float SumWithFilter = (float)dataTable.Compute("Sum(Salary)", "Salary > 5000");

            Console.WriteLine($"\nSum Salaries bigger than (5000) :  {SumWithFilter}\n\n");

            
            Console.WriteLine("Filter Country = Egypt\n\n");

            DataRow[] results = dataTable.Select("Country = 'Egypt'");

            for (int i = 0; i < results.Length; i++)
            {
                Console.Write($"ID: {results[i]["ID"]}".PadRight(10));
                Console.Write($"Name: {results[i]["Name"]}".PadRight(20));
                Console.Write($"Country: {results[i]["Country"]}".PadRight(20));
                Console.Write($"Salary: {results[i]["Salary"]}".PadRight(20));
                Console.Write($"Date: {results[i]["Date"]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

            Console.WriteLine("Filter Country = Egypt or Country = Jorden\n");

            results = dataTable.Select("Country = 'Egypt' or country = 'Jorden'");

            for (int i = 0; i < results.Length; i++)
            {
                Console.Write($"ID: {results[i]["ID"]}".PadRight(10));
                Console.Write($"Name: {results[i]["Name"]}".PadRight(20));
                Console.Write($"Country: {results[i]["Country"]}".PadRight(20));
                Console.Write($"Salary: {results[i]["Salary"]}".PadRight(20));
                Console.Write($"Date: {results[i]["Date"]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");


            Console.WriteLine("Sorted By Salary Asc\n");

            dataTable.DefaultView.Sort = "Salary";
            dataTable = dataTable.DefaultView.ToTable();
            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row["ID"]}".PadRight(10));
                Console.Write($"Name: {row["Name"]}".PadRight(20));
                Console.Write($"Country: {row["Country"]}".PadRight(20));
                Console.Write($"Salary: {row["Salary"]}".PadRight(20));
                Console.Write($"Date: {row["Date"]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");
           
            Console.WriteLine("Sorted By ID Desc\n");

            dataTable.DefaultView.Sort = "ID Desc";
            dataTable = dataTable.DefaultView.ToTable();
            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row[0]}".PadRight(10));
                Console.Write($"Name: {row[1]}".PadRight(20));
                Console.Write($"Country: {row[2]}".PadRight(20));
                Console.Write($"Salary: {row[3]}".PadRight(20));
                Console.Write($"Date: {row[4]}".PadRight(40));
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            Console.WriteLine("Sorted By Name Asc\n");

            results = dataTable.Select("", "Name");
            for (int i = 0; i < results.Length; i++)
            {
                Console.Write($"ID: {results[i]["ID"]}".PadRight(10));
                Console.Write($"Name: {results[i]["Name"]}".PadRight(20));
                Console.Write($"Country: {results[i]["Country"]}".PadRight(20));
                Console.Write($"Salary: {results[i]["Salary"]}".PadRight(20));
                Console.Write($"Date: {results[i]["Date"]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

            Console.WriteLine("Sorted By Name Desc\n");

            results = dataTable.Select("", "Name Desc");
            for (int i = 0; i < results.Length; i++)
            {
                Console.Write($"ID: {results[i]["ID"]}".PadRight(10));
                Console.Write($"Name: {results[i]["Name"]}".PadRight(20));
                Console.Write($"Country: {results[i]["Country"]}".PadRight(20));
                Console.Write($"Salary: {results[i]["Salary"]}".PadRight(20));
                Console.Write($"Date: {results[i]["Date"]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

            // =================================== 

            // Delete Row

            Console.WriteLine("Data Table After Delete Row ID = 4\n");

            // Select() تقوم بارجاع مراجع للصفوف التي في الذاكرة ولا تقوم بنسخها لذالك اي تعديل يحصل علي المصفوفة يتم تعديلة ايضا علي جدول البيانات الاصلي
            results = dataTable.Select("ID = 4");

            foreach (DataRow row in results)
            {
                // هذه الدالة تضع علامة علي الصف لنة محذوف واثناء الطباعة يتم تجاهل الصفوف المعلمة بمعني ان الصف مجوجود في الذاكرة
                row.Delete();
            }

            // هذه الدالة تحذف الصفوف التي تم وضع علامة حذف عليها فعليا من الذاكرة
            dataTable.AcceptChanges();

            //for (int i = 0; i < dataTable.Rows.Count; i++)
            //{
            //    Console.WriteLine($"ID: {dataTable.Rows[i]["ID"]}");
            //    Console.WriteLine($"Name: {dataTable.Rows[i]["Name"]}");
            //    Console.WriteLine($"Country: {dataTable.Rows[i]["Country"]}");
            //    Console.WriteLine($"Salary: {dataTable.Rows[i]["Salary"]}");
            //    Console.WriteLine($"Date: {dataTable.Rows[i]["Date"]}\n\n");
            //}

            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row[0]}".PadRight(10));
                Console.Write($"Name: {row[1]}".PadRight(20));
                Console.Write($"Country: {row[2]}".PadRight(20));
                Console.Write($"Salary: {row[3]}".PadRight(20));
                Console.Write($"Date: {row[4]}".PadRight(40));
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            // =================================

            // Update Row

            Console.WriteLine("Data Table After Update Row ID = 1\n");

            // Select() تقوم بارجاع مراجع للصفوف التي في الذاكرة ولا تقوم بنسخها لذالك اي تعديل يحصل علي المصفوفة يتم تعديلة ايضا علي جدول البيانات الاصلي
            results = dataTable.Select("ID = 1");

            foreach (DataRow row in results)
            {
                row["Name"] = "Maha";
                row["Salary"] = 10500;
            }

            // هذة الدالة تنفذ التعديلات فعليا علي الصفوف في الذاكرة
            dataTable.AcceptChanges();

            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row[0]}".PadRight(10));
                Console.Write($"Name: {row[1]}".PadRight(20));
                Console.Write($"Country: {row[2]}".PadRight(20));
                Console.Write($"Salary: {row[3]}".PadRight(20));
                Console.Write($"Date: {row[4]}".PadRight(40));
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            // ===================================================

            // Clear

            dataTable.Clear();
            dataTable.Rows.Clear();

            // =====================================================

            // Set Primary Key

            DataTable dataTable2 = new DataTable();

            dataTable2.Columns.Add("ID", typeof(int));
            dataTable2.Columns.Add("Name", typeof(string));
            dataTable2.Columns.Add("Country", typeof(string));
            dataTable2.Columns.Add("Salary", typeof(float));
            dataTable2.Columns.Add("Date", typeof(DateTime));

            dataTable2.Constraints.Add("PK_ID", dataTable2.Columns["ID"], true);

            //DataColumn[] PrimaryKeyColumns = new DataColumn[1];
            //PrimaryKeyColumns[0] = dataTable2.Columns["ID"];
            //dataTable2.PrimaryKey = PrimaryKeyColumns;

            //dataTable2.PrimaryKey = new DataColumn[] { dataTable2.Columns["ID"] };


            dataTable2.Rows.Add(1, "Ahmed", "Egypt", 5000, DateTime.Now);
            dataTable2.Rows.Add(new object[] { 2, "Ali", "Egypt", 4000, DateTime.Now });
            dataTable2.Rows.Add(3, "Sara", "Egypt", 3000, DateTime.Now);
            dataTable2.Rows.Add(4, "Hany", "Moroco", 2000, DateTime.Now);
            dataTable2.Rows.Add(5, "Tamer", "Germany", 6000, DateTime.Now);
            dataTable2.Rows.Add(6, "Ebrahim", "Jorden", 7000, DateTime.Now);


            // =====================================================

            // Set Auto Increment And Others

            DataTable dataTable3 = new DataTable();

            DataColumn col1 = new DataColumn();

            col1.ColumnName = "ID";
            col1.DataType = typeof(int);
            col1.AutoIncrement = true;
            col1.AutoIncrementSeed = 1;
            col1.AutoIncrementStep = 1;
            col1.AllowDBNull = false;
            col1.Unique = true;
            col1.Caption = "Emp ID";
            col1.ReadOnly = true;
            
            dataTable3.Columns.Add(col1);

            DataColumn col2 = new DataColumn();

            col2.ColumnName = "Name";
            col2.DataType = typeof(string);
            col2.AllowDBNull = false;

            dataTable3.Columns.Add(col2);

            dataTable3.Rows.Add(null, "Ahmed");
            dataTable3.Rows.Add(new object[] { null, "Ali"});
            dataTable3.Rows.Add(null, "Sara");
            dataTable3.Rows.Add(null, "Hany");
            dataTable3.Rows.Add(null, "Tamer");
            dataTable3.Rows.Add(null, "Ebrahim");


            
        }

        static void PracticeOnDataView()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("Country", typeof(string));
            dataTable.Columns.Add("Salary", typeof(float));
            dataTable.Columns.Add("Date", typeof(DateTime));

            dataTable.Rows.Add(1, "Ahmed", "Egypt", 5000, DateTime.Now);
            dataTable.Rows.Add(new object[] { 2, "Ahmed", "Egypt", 4000, DateTime.Now });
            dataTable.Rows.Add(3, "Sara", "Egypt", 3000, DateTime.Now);
            dataTable.Rows.Add(4, "Hany", "Moroco", 2000, DateTime.Now);
            dataTable.Rows.Add(5, "Tamer", "Germany", 6000, DateTime.Now);
            dataTable.Rows.Add(6, "Ebrahim", "Jorden", 7000, DateTime.Now);

            Console.WriteLine("\nPrinting From Data Table:\n");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.Write($"ID: {row[0]}".PadRight(10));
                Console.Write($"Name: {row[1]}".PadRight(20));
                Console.Write($"Country: {row[2]}".PadRight(20));
                Console.Write($"Salary: {row[3]}".PadRight(20));
                Console.Write($"Date: {row[4]}".PadRight(40));
                Console.WriteLine();
            }

            DataView view = dataTable.DefaultView;

            Console.WriteLine("\nPrinting From View:\n");
           
            for (int i = 0; i < view.Count; i++)
            {
                Console.Write($"ID: {view[i][0]}".PadRight(10));
                Console.Write($"Name: {view[i][1]}".PadRight(20));
                Console.Write($"Country: {view[i][2]}".PadRight(20));
                Console.Write($"Salary: {view[i][3]}".PadRight(20));
                Console.Write($"Date: {view[i][4]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

            //================================================

            //Filtring

            //view.RowFilter = "Salary > 5000 and Country = 'Germany'";

            //Console.WriteLine("\nResults After Filtering Using Salary > 5000 and Country = Germany:\n");

            //for (int i = 0; i < view.Count; i++)
            //{
            //    Console.Write($"ID: {view[i][0]}".PadRight(10));
            //    Console.Write($"Name: {view[i][1]}".PadRight(20));
            //    Console.Write($"Country: {view[i][2]}".PadRight(20));
            //    Console.Write($"Salary: {view[i][3]}".PadRight(20));
            //    Console.Write($"Date: {view[i][4]}".PadRight(40));
            //    Console.WriteLine();
            //}
            //Console.WriteLine("\n");

            //================================================

            //Sorting

            view.Sort = "Name";

            Console.WriteLine("\nResults After Sorting By Name Asc:\n");

            for (int i = 0; i < view.Count; i++)
            {
                Console.Write($"ID: {view[i][0]}".PadRight(10));
                Console.Write($"Name: {view[i][1]}".PadRight(20));
                Console.Write($"Country: {view[i][2]}".PadRight(20));
                Console.Write($"Salary: {view[i][3]}".PadRight(20));
                Console.Write($"Date: {view[i][4]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");
          
            //view.Sort = "Name , Salary";

            //Console.WriteLine("\nResults After Sorting By Name Asc And Salary Asc:\n");

            //for (int i = 0; i < view.Count; i++)
            //{
            //    Console.Write($"ID: {view[i][0]}".PadRight(10));
            //    Console.Write($"Name: {view[i][1]}".PadRight(20));
            //    Console.Write($"Country: {view[i][2]}".PadRight(20));
            //    Console.Write($"Salary: {view[i][3]}".PadRight(20));
            //    Console.Write($"Date: {view[i][4]}".PadRight(40));
            //    Console.WriteLine();
            //}
            //Console.WriteLine("\n");

            //view.Sort = "Salary Desc";

            //Console.WriteLine("\nResults After Sorting By Salary Desc:\n");

            //for (int i = 0; i < view.Count; i++)
            //{
            //    Console.Write($"ID: {view[i][0]}".PadRight(10));
            //    Console.Write($"Name: {view[i][1]}".PadRight(20));
            //    Console.Write($"Country: {view[i][2]}".PadRight(20));
            //    Console.Write($"Salary: {view[i][3]}".PadRight(20));
            //    Console.Write($"Date: {view[i][4]}".PadRight(40));
            //    Console.WriteLine();
            //}
            //Console.WriteLine("\n");

            //================================================

            //Serching

            int index = view.Find("Sara");

            DataRowView vrow = view[index];

            Console.WriteLine("\nFind Sara Info:\n");

            Console.Write($"ID: {vrow[0]}".PadRight(10));
            Console.Write($"Name: {vrow[1]}".PadRight(20));
            Console.Write($"Country: {vrow[2]}".PadRight(20));
            Console.Write($"Salary: {vrow[3]}".PadRight(20));
            Console.Write($"Date: {vrow[4]}".PadRight(40));

            Console.WriteLine("\n\nFind All Name Ahmed Infos:\n");

            DataRowView[] arrrows = view.FindRows("Ahmed");

            for (int i = 0; i < arrrows.Length; i++)
            {
                Console.Write($"ID: {arrrows[i][0]}".PadRight(10));
                Console.Write($"Name: {arrrows[i][1]}".PadRight(20));
                Console.Write($"Country: {arrrows[i][2]}".PadRight(20));
                Console.Write($"Salary: {arrrows[i][3]}".PadRight(20));
                Console.Write($"Date: {arrrows[i][4]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

            //================================================

            // Using more DataView On One DataTable

            DataView view1 = new DataView(dataTable);

            view1.RowFilter = "Salary > 3000";

            Console.WriteLine("\nFilter By Salary > 3000:\n");

            for (int i = 0; i < view1.Count; i++)
            {
                Console.Write($"ID: {view1[i][0]}".PadRight(10));
                Console.Write($"Name: {view1[i][1]}".PadRight(20));
                Console.Write($"Country: {view1[i][2]}".PadRight(20));
                Console.Write($"Salary: {view1[i][3]}".PadRight(20));
                Console.Write($"Date: {view1[i][4]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");


            DataView view2 = new DataView(dataTable);

            view2.RowFilter = "ID in (1,2,3)";

            Console.WriteLine("\nFilter By ID in (1, 2, 3):\n");

            for (int i = 0; i < view2.Count; i++)
            {
                Console.Write($"ID: {view2[i][0]}".PadRight(10));
                Console.Write($"Name: {view2[i][1]}".PadRight(20));
                Console.Write($"Country: {view2[i][2]}".PadRight(20));
                Console.Write($"Salary: {view2[i][3]}".PadRight(20));
                Console.Write($"Date: {view2[i][4]}".PadRight(40));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

           
        }

        static void PracticeOnDataSet()
        {
            DataTable dataTable1 = new DataTable();

            dataTable1.Columns.Add("ID", typeof(int));
            dataTable1.Columns.Add("Name", typeof(string));
            dataTable1.Columns.Add("Country", typeof(string));
            dataTable1.Columns.Add("Salary", typeof(float));

            dataTable1.Rows.Add(1, "Ahmed", "Egypt", 5000);
            dataTable1.Rows.Add(2, "Ali", "Egypt", 4000);
            dataTable1.Rows.Add(3, "Sara", "Egypt", 3000);
            dataTable1.Rows.Add(4, "Hany", "Moroco", 2000);

            DataTable dataTable2 = new DataTable();

            dataTable2.Columns.Add("DepartmentID", typeof(int));
            dataTable2.Columns.Add("DepartmentName", typeof(string));

            dataTable2.Rows.Add(1, "IT");
            dataTable2.Rows.Add(2, "Sales");


            DataSet ds = new DataSet();

            ds.Tables.Add(dataTable1);
            ds.Tables.Add(dataTable2);

            ds.Tables[0].TableName = "Employees";
            ds.Tables[1].TableName = "Departments";

            Console.WriteLine("\nPrinting Employees:\n");

            for (int i = 0; i < ds.Tables["Employees"].Rows.Count; i++)
            {
                Console.Write($"ID: {ds.Tables["Employees"].Rows[i]["ID"]}".PadRight(10));
                Console.Write($"Name: {ds.Tables["Employees"].Rows[i]["Name"]}".PadRight(20));
                Console.Write($"Country: {ds.Tables["Employees"].Rows[i]["Country"]}".PadRight(20));
                Console.Write($"Salary: {ds.Tables["Employees"].Rows[i]["Salary"]}".PadRight(20));
                Console.WriteLine();
            }

            Console.WriteLine("\nPrinting Departments:\n");

            for (int i = 0; i < ds.Tables["Departments"].Rows.Count; i++)
            {
                Console.Write($"Department ID: {ds.Tables["Departments"].Rows[i]["DepartmentID"]}".PadRight(20));
                Console.Write($"Department Name: {ds.Tables["Departments"].Rows[i]["DepartmentName"]}".PadRight(20));
                Console.WriteLine();
            }
            Console.WriteLine("\n");

        }

        static void PracticeOnDataSetAndDataAdapter()
        {
            DataSet ds = new DataSet();

            try
            {
                // =======================================================

                // Retrieve

                SqlConnection connection = new SqlConnection(_ConnectionString);

                string QueryGetAllContacts = "select * from [Contacts]";

                SqlDataAdapter AdapterContacts = new SqlDataAdapter(QueryGetAllContacts, connection);

                SqlCommandBuilder BuilderContacts = new SqlCommandBuilder(AdapterContacts);

                AdapterContacts.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                AdapterContacts.Fill(ds, "MyContacts");

                for (int i = 0; i < ds.Tables["MyContacts"].Rows.Count; i++)
                {
                    Console.Write($"Contact ID: {ds.Tables["MyContacts"].Rows[i]["ContactID"]}".PadRight(20));
                    Console.Write($"First Name: {ds.Tables["MyContacts"].Rows[i]["FirstName"]}".PadRight(25));
                    Console.Write($"Last Name: {ds.Tables["MyContacts"].Rows[i]["LastName"]}".PadRight(30));
                    Console.Write($"Email: {ds.Tables["MyContacts"].Rows[i]["Email"]}".PadRight(30));
                    Console.WriteLine();
                }

                // =======================================================

                // Update

                //ds.Tables["MyContacts"].Rows[0]["FirstName"] = "Mohammed";

                //for (int i = 0; i < ds.Tables["MyContacts"].Rows.Count; i++)
                //{
                //    if ((string)ds.Tables["MyContacts"].Rows[i]["FirstName"] == "Hosny")
                //    {
                //        ds.Tables["MyContacts"].Rows[i]["FirstName"] = "Mohammed";
                //        break;
                //    }
                //}

                //AdapterContacts.UpdateCommand = new SqlCommand("update [Contacts] set [FirstName] = 'Mohammed' where [ContactID] = 4;", connection);

                //AdapterContacts.Update(ds, "MyContacts");

                // =================================================

                //string QueryGetAllCountries = "select * from [Countries]";

                //SqlDataAdapter AdapterCountries = new SqlDataAdapter(QueryGetAllCountries, connection);

                //SqlCommandBuilder BuilderCountries = new SqlCommandBuilder(AdapterCountries);

                //AdapterCountries.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                //AdapterCountries.Fill(ds, "MyCountries");

                // ==============================================================================

                // Update

                //ds.Tables["MyCountries"].Rows[0]["CountryName"] = "Elgazaar";

                //for (int i = 0; i < ds.Tables["MyCountries"].Rows.Count; i++)
                //{
                //    if ((string)ds.Tables["MyCountries"].Rows[i]["CountryName"] == "Moroco")
                //    {
                //        ds.Tables["MyCountries"].Rows[i]["CountryName"] = "Elgazaar";
                //        break;
                //    }
                //}


                // ==============================================================================

                // Add

                //ds.Tables["MyCountries"].Rows.Add(null, "b", null, null);


                // ==============================================================================

                // Delete

                //for (int i = 0; i < ds.Tables["MyCountries"].Rows.Count; i++)
                //{
                //    if ((string)ds.Tables["MyCountries"].Rows[i]["CountryName"] == "k" || (string)ds.Tables["MyCountries"].Rows[i]["CountryName"] == "m" || (string)ds.Tables["MyCountries"].Rows[i]["CountryName"] == "b")
                //    {
                //        ds.Tables["MyCountries"].Rows[i].Delete();
                //    }
                //}

                //AdapterCountries.Update(ds, "MyCountries");

                // ===================================================================

                // Add Relation Foreign Key


                //ds.Relations.Add("Countries_Contacts", ds.Tables["MyCountries"].Columns["CountryID"], ds.Tables["MyContacts"].Columns["CountryID"]);

                //DataRow row = null;

                //for (int i = 0; i < ds.Tables["MyCountries"].Rows.Count; i++)
                //{
                //    if ((string)ds.Tables["MyCountries"].Rows[i]["CountryName"] == "Egypt")
                //    {
                //        row = ds.Tables["MyCountries"].Rows[i];
                //        break;
                //    }
                //}

                //DataRow[] rows;

                //if (row != null)
                //{
                //    rows = row.GetChildRows("Countries_Contacts");

                //    for (int i = 0; i < rows.Length; i++)
                //    {
                //        Console.Write($"Contact ID: {rows[i]["ContactID"]}".PadRight(20));
                //        Console.Write($"First Name: {rows[i]["FirstName"]}".PadRight(30));
                //        Console.Write($"Last Name: {rows[i]["LastName"]}".PadRight(20));
                //        Console.Write($"Email: {rows[i]["Email"]}".PadRight(30));
                //        Console.WriteLine();
                //    }
                //}

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erorr: {ex.Message}");
            }
        }



       

        static void Main(string[] args)
        {
            //PrintAllContacts();
            //PrintAllContacts_Using();
            //PrintAllContactsWithParameters("Jane", 1);
            //PrintAllContactsWithParameterStartWith("j");
            //PrintAllContactsWithParameterEndWith("ne");
            //PrintAllContactsWithParameterContains("aekut");
            //Console.WriteLine(GetSingleValueWithParameter(1));

            //ContactInfo contactInfo = new ContactInfo();
            //if (FindSingleContactByID(1, ref contactInfo))
            //{
            //    PrintSingleContact(contactInfo);
            //}
            //else
            //{
            //    Console.WriteLine($"No Contact With This ID");
            //}

            //====================================================

            //GetAllVehicles_Review("coupe", 16);
            //GetAllVehicles_Review("c");
            //Console.WriteLine(GetAllVehicles_Review("coupe", 16));

            //====================================================

            //ContactInfo contactInfo = new ContactInfo
            //{
            //    FirstName = "Mohammed",
            //    LastName = "Abo-Hadhoud",
            //    Email = "Mohammed12_@Gmail",
            //    Phone = "01023159634",
            //    Address = "afvsdl",
            //    CountryID = 1
            //};

            //AddNewContact(contactInfo);

            //ContactInfo contactInfo2 = new ContactInfo
            //{
            //    FirstName = "Sara",
            //    LastName = "Ahmed",
            //    Email = "Sara12_@Gmail",
            //    Phone = "01023159634",
            //    Address = "afvsdl",
            //    CountryID = 1
            //};

            //AddNewContactAndGetAutoID(contactInfo2);

            //UpdateContactFirstName("Ahmed");

            //DeleteContactByFirstName("ali");

            //DeleteManyContactsByID_Safty(new int[] { 1, 2, 3, 4 });

            //DeleteManyContactsByID_UseInStatement_Safty(new int[] { 5, 6, 7 });

            //DeleteManyContactsByID_UseInStatement_Daneger("1, 2, 3");
            //DeleteManyContactsByID_UseInStatement_Daneger("1); drop table Contacts2;--");

            //==========================================

            //PracticeOnDataTable();

            //==========================================

            //PracticeOnDataView();

            //==========================================

            //PracticeOnDataSet();

            //==========================================

            //PracticeOnDataSetAndDataAdapter();

        }





















    }
}
