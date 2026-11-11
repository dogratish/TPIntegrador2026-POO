using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Integrador2026.Entidades;
using Microsoft.Data.SqlClient;

namespace Integrador2026.Datos
{
    public class Dal
    {
        public static string SQL = string.Empty; // guarda la sentencia SQL

        // Devuelve todos los productos
        public DataSet BuscarProductos()
        {
            SQL = "SELECT * FROM PRODUCTO ORDER BY ID_PRODUCTO";

            SqlConnection con = new SqlConnection(Conexion.sConnection); // conexión a la base
            DataSet objDataset = new DataSet(); // guarda los datos en memoria
            SqlCommand cmd = new SqlCommand(SQL, con); // la sentencia a ejecutar
            SqlDataAdapter da = new SqlDataAdapter(); // puente entre la base y el DataSet
            da.SelectCommand = cmd;

            try
            {
                da.Fill(objDataset); // ejecuta la consulta y carga los datos
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
            return objDataset;
        }

        // Devuelve los productos cuyo nombre o descripción contienen el texto buscado
        public DataSet BuscarProductosPorTexto(string pTexto)
        {
            SQL = "SELECT * FROM PRODUCTO " +
                  "WHERE NOMBRE LIKE @texto OR DESCRIPCION LIKE @texto " +
                  "ORDER BY ID_PRODUCTO";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            DataSet objDataset = new DataSet();
            SqlCommand cmd = new SqlCommand(SQL, con);
            // el texto viaja como parámetro (@texto), no pegado dentro de la consulta
            cmd.Parameters.AddWithValue("@texto", "%" + pTexto.Trim() + "%");
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            try
            {
                da.Fill(objDataset);
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
            return objDataset;
        }

        // Indica si ya hay un producto con el mismo nombre y la misma descripción
        public bool ExisteProducto(string pNombre, string pDescripcion)
        {
            SQL = "SELECT COUNT(*) FROM PRODUCTO " +
                  "WHERE LTRIM(RTRIM(NOMBRE)) = @nombre " +
                  "AND LTRIM(RTRIM(DESCRIPCION)) = @descripcion";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@nombre", pNombre.Trim());
            cmd.Parameters.AddWithValue("@descripcion", pDescripcion.Trim());

            try
            {
                con.Open();
                int cantidad = Convert.ToInt32(cmd.ExecuteScalar()); // devuelve un solo valor
                return cantidad > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // Inserta un producto nuevo. Devuelve la cantidad de filas agregadas (1 si salió bien)
        public int AgregarProducto(Producto pProducto)
        {
            SQL = "INSERT INTO PRODUCTO (NOMBRE, DESCRIPCION, PRECIOCOSTO, MARGEN, IVA, " +
                  "PRECIOBRUTO, PRECIOVENTA, PROVEEDOR, CATEGORIA, SUBCATEGORIA) " +
                  "VALUES (@nombre, @descripcion, @costo, @margen, @iva, " +
                  "@bruto, @venta, @proveedor, @categoria, @subcategoria)";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@nombre", pProducto.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", pProducto.Descripcion);
            cmd.Parameters.AddWithValue("@costo", pProducto.PrecioCosto);
            cmd.Parameters.AddWithValue("@margen", Convert.ToDecimal(pProducto.Margen));
            cmd.Parameters.AddWithValue("@iva", Convert.ToInt32(pProducto.IVA));
            cmd.Parameters.AddWithValue("@bruto", pProducto.PrecioBruto);
            cmd.Parameters.AddWithValue("@venta", pProducto.PrecioVenta);
            cmd.Parameters.AddWithValue("@proveedor", pProducto.Proveedor);
            cmd.Parameters.AddWithValue("@categoria", pProducto.Categoria);
            cmd.Parameters.AddWithValue("@subcategoria", pProducto.SubCategoria);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery(); // ejecuta el INSERT
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // Modifica un producto existente
        public int ModificarProducto(Producto pProducto, int idProducto)
        {
            SQL = "UPDATE PRODUCTO SET NOMBRE=@nombre, DESCRIPCION=@descripcion, PRECIOCOSTO=@costo, " +
                  "MARGEN=@margen, IVA=@iva, PRECIOBRUTO=@bruto, PRECIOVENTA=@venta, " +
                  "PROVEEDOR=@proveedor, CATEGORIA=@categoria, SUBCATEGORIA=@subcategoria " +
                  "WHERE ID_PRODUCTO=@id";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);

            cmd.Parameters.AddWithValue("@nombre", pProducto.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", pProducto.Descripcion);
            cmd.Parameters.AddWithValue("@costo", pProducto.PrecioCosto);
            cmd.Parameters.AddWithValue("@margen", Convert.ToDecimal(pProducto.Margen));
            cmd.Parameters.AddWithValue("@iva", Convert.ToInt32(pProducto.IVA));
            cmd.Parameters.AddWithValue("@bruto", pProducto.PrecioBruto);
            cmd.Parameters.AddWithValue("@venta", pProducto.PrecioVenta);
            cmd.Parameters.AddWithValue("@proveedor", pProducto.Proveedor);
            cmd.Parameters.AddWithValue("@categoria", pProducto.Categoria);
            cmd.Parameters.AddWithValue("@subcategoria", pProducto.SubCategoria);
            cmd.Parameters.AddWithValue("@id", idProducto);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos al modificar. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }
        public int EliminarProducto(int idProducto)
        {
            SQL = "DELETE FROM PRODUCTO WHERE ID_PRODUCTO=@id";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@id", idProducto);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos al eliminar. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // ---------- VENDEDORES ----------

        // Devuelve todos los vendedores
        public DataSet BuscarVendedores()
        {
            SQL = "SELECT * FROM VENDEDOR ORDER BY ID_VENDEDOR";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            DataSet objDataset = new DataSet();
            SqlCommand cmd = new SqlCommand(SQL, con);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            try
            {
                da.Fill(objDataset);
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
            return objDataset;
        }

        // Devuelve los vendedores cuyo nombre, apellido, DNI o CUIT contienen el texto buscado
        public DataSet BuscarVendedoresPorTexto(string pTexto)
        {
            SQL = "SELECT * FROM VENDEDOR " +
                  "WHERE NOMBRE LIKE @texto OR APELLIDO LIKE @texto " +
                  "OR DNI LIKE @texto OR CUIT LIKE @texto " +
                  "ORDER BY ID_VENDEDOR";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            DataSet objDataset = new DataSet();
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@texto", "%" + pTexto.Trim() + "%");
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;

            try
            {
                da.Fill(objDataset);
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
            return objDataset;
        }

        // Indica si ya existe otro vendedor con ese DNI o ese CUIT (pIdExcluir = el que se está modificando)
        public bool ExisteVendedor(string pDni, string pCuit, int pIdExcluir)
        {
            SQL = "SELECT COUNT(*) FROM VENDEDOR " +
                  "WHERE (DNI = @dni OR CUIT = @cuit) AND ID_VENDEDOR <> @id";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@dni", pDni);
            cmd.Parameters.AddWithValue("@cuit", pCuit);
            cmd.Parameters.AddWithValue("@id", pIdExcluir);

            try
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // Inserta un vendedor nuevo
        public int AgregarVendedor(Vendedor pVendedor)
        {
            SQL = "INSERT INTO VENDEDOR (NOMBRE, APELLIDO, DNI, CUIT) " +
                  "VALUES (@nombre, @apellido, @dni, @cuit)";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@nombre", pVendedor.Nombre);
            cmd.Parameters.AddWithValue("@apellido", pVendedor.Apellido);
            cmd.Parameters.AddWithValue("@dni", pVendedor.DNI);
            cmd.Parameters.AddWithValue("@cuit", pVendedor.CUIT);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // Modifica un vendedor existente
        public int ModificarVendedor(Vendedor pVendedor, int idVendedor)
        {
            SQL = "UPDATE VENDEDOR SET NOMBRE=@nombre, APELLIDO=@apellido, DNI=@dni, CUIT=@cuit " +
                  "WHERE ID_VENDEDOR=@id";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@nombre", pVendedor.Nombre);
            cmd.Parameters.AddWithValue("@apellido", pVendedor.Apellido);
            cmd.Parameters.AddWithValue("@dni", pVendedor.DNI);
            cmd.Parameters.AddWithValue("@cuit", pVendedor.CUIT);
            cmd.Parameters.AddWithValue("@id", idVendedor);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos al modificar. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }

        // Elimina un vendedor
        public int EliminarVendedor(int idVendedor)
        {
            SQL = "DELETE FROM VENDEDOR WHERE ID_VENDEDOR=@id";

            SqlConnection con = new SqlConnection(Conexion.sConnection);
            SqlCommand cmd = new SqlCommand(SQL, con);
            cmd.Parameters.AddWithValue("@id", idVendedor);

            try
            {
                con.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la Base de Datos al eliminar. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
                con.Dispose();
                cmd.Dispose();
            }
        }
    }
}