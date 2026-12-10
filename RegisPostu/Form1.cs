using CapaEntidades;
using CapaNegocio;


namespace RegisPostu
{
    public partial class Form1 : Form
    {
        int IdSeleccionado;
        int columnaOrdenada = -1;
        bool ordenAscendente = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCargo.Text == "" || cbEmpresa.Text == "" || cbSitioWeb.Text == "")
                {
                    MessageBox.Show("Los campos 'Cargo', 'Empresa', 'Sitio Web', no pueden estar en blanco", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int empresaFinalId = -1;
                if (cbEmpresa.SelectedIndex != -1)
                {
                    empresaFinalId = Convert.ToInt32(cbEmpresa.SelectedValue);
                }
                else
                {
                    CompanyNegocio company = new CompanyNegocio();

                    if (company.VerificaCompany(cbEmpresa.Text) == true)
                    {
                        MessageBox.Show("Escribiste una empresa que ya existe. Por favor, selecciónala de la lista desplegable.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    empresaFinalId = company.RegistrarCompany(cbEmpresa.Text);
                    Cargarempresas();

                }

                int sitioWebFinalId = -1;
                if (cbSitioWeb.SelectedIndex != -1)
                {
                    sitioWebFinalId = Convert.ToInt32(cbSitioWeb.SelectedValue);
                }
                else
                {
                    SitioWebNegocio sitioWebNegocio = new SitioWebNegocio();
                    if (sitioWebNegocio.ConfirmaWEB(cbSitioWeb.Text) == true)
                    {
                        MessageBox.Show("Escribiste un sitio web que ya existe. Por favor, selecciónalo de la lista desplegable.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    sitioWebFinalId = sitioWebNegocio.InsertSitioWeb(cbSitioWeb.Text);
                    CargarSitioWEB();
                }

                if (btnRegistrar.Text == "REGISTRAR")
                {
                    string cargo = txtCargo.Text;
                    DateTime fecha = dtpFechaPostu.Value;
                    int estado = Convert.ToInt32(cbEstado.SelectedValue);

                    PostuNegocio postu = new PostuNegocio();
                    postu.RegistraPostu(cargo, fecha, estado, sitioWebFinalId, empresaFinalId);
                    MessageBox.Show("Postulacion Registrada con exito", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarPostulaciones();
                    btnLimpiar_Click(sender, e);

                }
                if (btnRegistrar.Text == "ACTUALIZAR")
                {
                    string cargoAct = txtCargo.Text;
                    DateTime fechaAct = dtpFechaPostu.Value;
                    int estadoAct = Convert.ToInt32(cbEstado.SelectedValue);
                    PostuNegocio postu = new PostuNegocio();
                    if (postu.ActualizarPostu(IdSeleccionado, cargoAct, empresaFinalId, sitioWebFinalId, fechaAct, estadoAct) == true)
                    {
                        MessageBox.Show("Postulación Actualizada", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarPostulaciones();
                        btnLimpiar_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }


        private void btnAddEmpresa_Click(object sender, EventArgs e)
        {
            try
            {
                string nuevaEmpresa = cbEmpresa.Text;

                if (nuevaEmpresa == "")
                {
                    MessageBox.Show("Por favor indique un nombre de empresa", "Campo Vacio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea agregar '{nuevaEmpresa}' al listado de empresas?",
                                             "Confirmar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    CompanyNegocio company = new CompanyNegocio();
                    if (company.VerificaCompany(nuevaEmpresa) == true)
                    {
                        MessageBox.Show("Esta empresa ya se encuentra registrada en el sistema.", "Empresa Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Cargarempresas();
                        return;
                    }


                    int idGenerado = company.RegistrarCompany(nuevaEmpresa);
                    MessageBox.Show($"La empresa se registro exitosamente con el ID: {idGenerado}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                Cargarempresas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void btnBorrarEmpresa_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbEmpresa.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una empresa", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show($"¿Esta seguro que desea eliminar {cbEmpresa.Text}?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (respuesta == DialogResult.Yes)
                {
                    CompanyNegocio company = new CompanyNegocio();
                    if (company.EliminarCompany(Convert.ToInt32(cbEmpresa.SelectedValue)) == false)
                    {
                        MessageBox.Show("La empresa no se encontro o esta en uso en una postulación", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Empresa eliminada con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Cargarempresas();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Cargarempresas();
                CargarSitioWEB();
                CargarEstados();
                CargarPostulaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void Cargarempresas()
        {

            CompanyNegocio company = new CompanyNegocio();
            var listEmpresas = company.MostrarCompanys();
            cbEmpresa.DataSource = listEmpresas;
            cbEmpresa.DisplayMember = "name_company";
            cbEmpresa.ValueMember = "id_company";
            cbEmpresa.SelectedIndex = -1;

        }

        private void CargarSitioWEB()
        {

            SitioWebNegocio sitioWebNegocio = new SitioWebNegocio();
            var listwebsite = sitioWebNegocio.MostrarSitioWeb();
            cbSitioWeb.DataSource = listwebsite;
            cbSitioWeb.DisplayMember = "name_website";
            cbSitioWeb.ValueMember = "id_website";
            cbSitioWeb.SelectedIndex = -1;

        }

        private void CargarEstados()
        {

            EstadoPostuNegocio estado = new EstadoPostuNegocio();
            var listEstado = estado.mostrarEstados();
            cbEstado.DataSource = listEstado;
            cbEstado.DisplayMember = "estado";
            cbEstado.ValueMember = "id_postu";
            cbEstado.SelectedIndex = 0;


        }

        private void CargarPostulaciones()
        {

            PostuNegocio postu = new PostuNegocio();

            var listaoriginal = postu.PostuListar();
            var listabonita = listaoriginal.Select(x => new
            {
                ID = x.id_postu,
                Cargo = x.cargo_postu,
                Fecha = x.date_postu,
                Empresa = x.Empresa.name_company,
                Sitio = x.SitioWeb.name_website,
                Estado = x.estado_postulacion.estado
            }).ToList();
            dgvHistorial.DataSource = listabonita;
            dgvHistorial.Columns["ID"].Visible = false;
            dgvHistorial.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvHistorial.ClearSelection();

        }

        private void btnAddSitioWeb_Click(object sender, EventArgs e)
        {
            try
            {
                string nuevoSitioWeb = cbSitioWeb.Text;

                if (nuevoSitioWeb == "")
                {
                    MessageBox.Show("Por favor indique un nombre de Sitio Web", "Campo Vacio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea agregar '{nuevoSitioWeb}' al listado de empresas?",
                                             "Confirmar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    SitioWebNegocio sitioWebNegocio = new SitioWebNegocio();
                    if (sitioWebNegocio.ConfirmaWEB(nuevoSitioWeb) == true)
                    {
                        MessageBox.Show("Este sitio web ya se encuentra registrado en el sistema.", "Empresa Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CargarSitioWEB();
                        return;
                    }
                    int capturaID = sitioWebNegocio.InsertSitioWeb(nuevoSitioWeb);
                    MessageBox.Show($"La empresa se registro exitosamente con el ID: {capturaID}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarSitioWEB();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }

        }

        private void btnBorrarSitioWeb_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbSitioWeb.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un sitio web", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult respuesta = MessageBox.Show($"¿Esta seguro que desea eliminar {cbSitioWeb.Text}?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (respuesta == DialogResult.Yes)
                {
                    SitioWebNegocio website = new SitioWebNegocio();
                    if (website.RemoveWebSite(Convert.ToInt32(cbSitioWeb.SelectedValue)) == false)
                    {
                        MessageBox.Show("El sitio web que se intenta eliminar no existe o esta en uso en una postulación", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Sitio Web eliminado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarSitioWEB();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void dgvHistorial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow Fila = dgvHistorial.Rows[e.RowIndex];
                    IdSeleccionado = Convert.ToInt32(Fila.Cells[0].Value);
                    txtCargo.Text = Fila.Cells[1].Value.ToString();
                    dtpFechaPostu.Value = Convert.ToDateTime(Fila.Cells[2].Value);
                    cbEmpresa.Text = Fila.Cells[3].Value.ToString();
                    cbSitioWeb.Text = Fila.Cells[4].Value.ToString();
                    cbEstado.Text = Fila.Cells[5].Value.ToString();
                    btnRegistrar.Text = "ACTUALIZAR";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                txtCargo.Text = string.Empty;
                cbEmpresa.SelectedIndex = -1;
                cbEstado.SelectedIndex = 0;
                cbSitioWeb.SelectedIndex = -1;
                dtpFechaPostu.Value = DateTime.Now;
                btnRegistrar.Text = "REGISTRAR";
                dgvHistorial.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (IdSeleccionado == 0)
                {
                    MessageBox.Show("Debes Seleccionar una fila", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (IdSeleccionado > 0)
                {
                    DialogResult respuesta = MessageBox.Show($"¿Esta seguro que desea eliminar esta postulación?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (respuesta == DialogResult.Yes)
                    {
                        PostuNegocio postu = new PostuNegocio();
                        if (postu.EliminarPostuNegocio(IdSeleccionado) == true)
                        {
                            MessageBox.Show("Postulación eliminada con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarPostulaciones();
                            btnLimpiar_Click(sender, e);
                            IdSeleccionado = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void GuardarError(Exception ex)
        {
            try
            {
                string rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                string archivo = Path.Combine(rutaBase, "errores_sistema.txt");
                string reporte = $"[{DateTime.Now}] TIPO: {ex.GetType().Name} | MENSAJE: {ex.Message}\n";
                if (ex.InnerException != null)
                {
                    reporte += $"SUB-ERROR: {ex.InnerException.Message}\n";
                }
                reporte += $"RUTEO: {ex.StackTrace}\n";
                reporte += "---------------------------------------------------------\n";

                File.AppendAllText(archivo, reporte);
            }
            catch
            {

            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                RefrescarGrilla();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void dgvHistorial_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                PostuNegocio postu = new PostuNegocio();
                var listaOrdenada = postu.PostuListar();
                
                if (columnaOrdenada == e.ColumnIndex)
                {
                    ordenAscendente = !ordenAscendente;
                }
                else
                {
                    columnaOrdenada = e.ColumnIndex;
                    ordenAscendente = true;
                }
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado");
                GuardarError(ex);
            }
        }

        private void RefrescarGrilla()
        {
            try
            {
                PostuNegocio postu = new PostuNegocio();
                var listaoriginal = postu.PostuListar();
                var listaProcesada = listaoriginal; 

                string textUser = txtFiltro.Text.ToLower();
                if (!string.IsNullOrEmpty(textUser))
                {
                    listaProcesada = listaoriginal.Where(x =>
                        x.cargo_postu.ToLower().Contains(textUser) ||
                        x.Empresa.name_company.ToLower().Contains(textUser) ||
                        x.SitioWeb.name_website.ToLower().Contains(textUser) ||
                        x.estado_postulacion.estado.ToLower().Contains(textUser)).ToList();
                }

                if (columnaOrdenada != -1)
                {
                    switch (columnaOrdenada)
                    {
                        case 1:
                            listaProcesada = ordenAscendente
                                ? listaProcesada.OrderBy(x => x.cargo_postu).ToList()
                                : listaProcesada.OrderByDescending(x => x.cargo_postu).ToList();
                            break;
                        case 2:
                            listaProcesada = ordenAscendente
                               ? listaProcesada.OrderBy(x => x.date_postu).ToList()
                               : listaProcesada.OrderByDescending(x => x.date_postu).ToList();
                            break;
                        case 3:
                            listaProcesada = ordenAscendente
                                ? listaProcesada.OrderBy(x => x.Empresa.name_company).ToList()
                                : listaProcesada.OrderByDescending(x => x.Empresa.name_company).ToList();
                            break;
                        case 4:
                            listaProcesada = ordenAscendente
                                ? listaProcesada.OrderBy(x => x.SitioWeb.name_website).ToList()
                                : listaProcesada.OrderByDescending(x => x.SitioWeb.name_website).ToList();
                            break;
                        case 5:
                            listaProcesada = ordenAscendente
                                ? listaProcesada.OrderBy(x => x.estado_postulacion.estado).ToList()
                                : listaProcesada.OrderByDescending(x => x.estado_postulacion.estado).ToList();
                            break;
                    }
                }
                
                var listaBonita = listaProcesada.Select(x => new
                {
                    ID = x.id_postu,
                    Cargo = x.cargo_postu,
                    Fecha = x.date_postu,
                    Empresa = x.Empresa.name_company,
                    Sitio = x.SitioWeb.name_website,
                    Estado = x.estado_postulacion.estado
                }).ToList();

                dgvHistorial.DataSource = listaBonita;
                dgvHistorial.Columns["ID"].Visible = false;
                dgvHistorial.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvHistorial.ClearSelection(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ups ocurrio un error inesperado al refrescar la grilla");
                GuardarError(ex);
            }
        }

    }
}
