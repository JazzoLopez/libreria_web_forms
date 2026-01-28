<%@ Page Title="Libros"
    Language="C#"
    MasterPageFile="~/Shared/TemplateBooks.Master"
    AutoEventWireup="true"
    CodeBehind="Book.aspx.cs"
    Inherits="Libreria.WebApp.Store.Book" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../Scripts/book-validations.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <asp:UpdateProgress ID="updProgressLibros" runat="server" AssociatedUpdatePanelID="upnLibros">
        <ProgressTemplate>
            <div style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(255,255,255,0.7); z-index: 9999; display: flex; align-items: center; justify-content: center;">
                <div class="text-center">
                    <div class="spinner-border text-primary" role="status"></div>
                    <p class="mt-2 fw-bold text-dark">Procesando solicitud...</p>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <div class="container mt-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h1>Gestión de Libros</h1>
        </div>

        <asp:UpdatePanel ID="upnLibros" runat="server" UpdateMode="Always">
            <ContentTemplate>
                
                <asp:HiddenField ID="hfLibroId" runat="server" />
                <asp:Label ID="lblDebug" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

                <div class="card shadow-sm mb-4">
                    <div class="card-header bg-dark text-white text-uppercase small fw-bold">
                        <i class="fa fa-book me-2"></i>Registro de Libro
                    </div>
                    <div class="card-body">
                        <div class="row g-3">
                            <div class="col-md-4">
                                <label class="form-label small fw-bold">Título</label>
                                <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control form-control-sm js-titulo" placeholder="Ej. Cien años de soledad" />
                                <small class="text-danger js-error-titulo d-none">El título es requerido</small>
                            </div>
                            <div class="col-md-2">
                                <label class="form-label small fw-bold">Precio</label>
                                <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control form-control-sm js-precio" TextMode="Number" step="0.01" placeholder="0.00" />
                                <small class="text-danger js-error-precio d-none">Precio inválido</small>
                            </div>
                            <div class="col-md-2">
                                <label class="form-label small fw-bold">Stock</label>
                                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control form-control-sm js-stock" TextMode="Number" placeholder="Cant." />
                                <small class="text-danger js-error-stock d-none">Stock requerido</small>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label small fw-bold">Fecha Publicación</label>
                                <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control form-control-sm js-fecha" TextMode="Date" />
                                <small class="text-danger js-error-fecha d-none">Seleccione una fecha</small>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label small fw-bold">Categoría</label>
                                <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select form-select-sm js-categoria"></asp:DropDownList>
                                <small class="text-danger js-error-categoria d-none">Seleccione categoría</small>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label small fw-bold">Autor</label>
                                <asp:DropDownList ID="ddlAutor" runat="server" CssClass="form-select form-select-sm js-autor"></asp:DropDownList>
                                <small class="text-danger js-error-autor d-none">Seleccione autor</small>
                            </div>
                            <div class="col-md-4 d-flex align-items-end">
                                <asp:Button ID="btnGuardarLibro" runat="server" Text="Guardar Libro" 
                                    CssClass="btn btn-primary w-100 btn-sm" 
                                    OnClientClick="if(!validarLibro()) return false;" 
                                    OnClick="BtnGuardarLibro_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card shadow-sm">
                    <div class="card-body p-0">
                        <asp:GridView ID="gvLibros" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-hover mb-0"
                            DataKeyNames="LibroId"
                            OnRowCommand="gvLibros_RowCommand"
                            AllowPaging="true"
                            PageSize="5"
                            OnPageIndexChanging="gvLibros_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="Titulo" HeaderText="Título" />
                                <asp:BoundField DataField="NombreAutor" HeaderText="Autor" />
                                <asp:BoundField DataField="Precio" HeaderText="Precio" DataFormatString="{0:C}" />
                                <asp:BoundField DataField="Stock" HeaderText="Stock" />
                                
                                <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditar" runat="server"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("LibroId") %>'
                                            CssClass="btn btn-outline-primary btn-sm me-1"
                                            CausesValidation="false">
                                            <i class="fa fa-pencil"></i> Editar
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnEliminar" runat="server"
                                            CssClass="btn btn-outline-danger btn-sm"
                                            CausesValidation="false"
                                            OnClientClick='<%# "abrirModalEliminar(" + Eval("LibroId") + "); return false;" %>'>
                                            <i class="fa fa-minus-circle"></i> Eliminar
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pagination-container pt-3 pb-3" HorizontalAlign="Center" />
                            <EmptyDataTemplate>
                                <div class="p-4 text-center text-muted">No hay libros registrados.</div>
                            </EmptyDataTemplate>
                         </asp:GridView>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <asp:HiddenField ID="hfIdEliminar" runat="server" />
    <div class="modal fade" id="confirmDeleteModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title">¿Estás seguro?</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <p>Esta acción no se puede deshacer. Este libro será eliminado permanentemente.</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server"
                        Text="Eliminar permanentemente"
                        CssClass="btn btn-danger"
                        OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>