using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;
using System.Runtime.CompilerServices;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryDepartamentos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "SELECT * FROM DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> depts = new List<Departamento>();

                while(await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento();
                dept.Numero = int.Parse(this.reader["DEPT_NO"].ToString());
                dept.Nombre = this.reader["DNOMBRE"].ToString();
                dept.Localidad = this.reader["LOC"].ToString();
                depts.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return depts;
        }

        public async Task<Departamento> GetDepartamentoDetallesAsync(int numero)
        {
            string sql = "SELECT * FROM DEPT WHERE DEPT_NO=@numero";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@numero", numero);
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento dept = new Departamento();
            await this.reader.ReadAsync();
            dept.Numero = int.Parse(this.reader["DEPT_NO"].ToString());
            dept.Nombre = this.reader["DNOMBRE"].ToString();
            dept.Localidad = this.reader["LOC"].ToString();

            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return dept;       

        }

        public async Task InsertarDepartamentoAsync(int numero, string nombre, string localidad)
        {
            string sql = "SP_INSERT_DEPARTAMENTO_ADONET";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@numero", numero);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task EditarDepartamentoAsync(int numero, string nombre, string localidad)
        {
            string sql = "SP_EDITAR_DEPT_ADONET";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@numero", numero);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            
        }
        public async Task DeleteDepartamentoAsync(int dept_no)
        {
            string sql = "delete from DEPT where DEPT_NO=@dept_no";
            this.com.Parameters.AddWithValue("@dept_no", dept_no);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

        }


    }
}
