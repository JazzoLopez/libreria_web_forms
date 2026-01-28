<%@ Page Title="Autores"
    Language="C#"
    MasterPageFile="~/Shared/TemplateBooks.Master"
    AutoEventWireup="true"
    CodeBehind="Autor.aspx.cs"
    Inherits="Libreria.WebApp.Store.Autor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../Scripts/book-validations.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdateProgress ID="updProgress" runat="server" AssociatedUpdatePanelID="upnAutores">
        <ProgressTemplate>
            <div style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(255,255,255,0.7); z-index: 9999; display: flex; align-items: center; justify-content: center;">
                <div class="text-center">
                    <div class="spinner-border text-primary" role="status"></div>
                    <p class="mt-2 fw-bold">Procesando...</p>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <div class="container mt-4">
        <h1>Gestión de Autores</h1> <asp:UpdatePanel ID="upnAutores" runat="server">
            <ContentTemplate>
                
                <asp:Label ID="lblDebug" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

                <div class="card shadow-sm mb-4">
                    <div class="card-header bg-dark text-white">
                        <h5 class="mb-0">Registrar / Editar Autor</h5>
                    </div>
                    <div class="card-body">
                        <div class="row g-3">
                            <div class="col-md-5">
                                <label class="form-label small fw-bold">Nombre del Autor</label>
                                <asp:TextBox ID="txtNombreAutor" runat="server" CssClass="form-control js-nombre" placeholder="Ej. Gabriel García Márquez" />
                                <small class="text-danger js-error-nombre d-none">El nombre es requerido</small>
                            </div>
                            <div class="col-md-5">
                                <label class="form-label small fw-bold">Nacionalidad</label>
                                <asp:TextBox ID="txtNacionalidad" runat="server" CssClass="form-control js-nacionalidad" placeholder="Ej. Colombiano" />
                                <small class="text-danger js-error-nacionalidad d-none">La nacionalidad es requerida</small>
                            </div>
                            <div class="col-md-2 d-flex align-items-end">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Autor" CssClass="btn btn-info w-100"
                                    OnClientClick="if(!validarAutor()) return false;" OnClick="btnGuardar_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card shadow-sm">
                    <div class="card-header bg-light">
                        <div class="row align-items-center">
                            <div class="col">
                                <h5 class="mb-0">Listado de Autores</h5>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <asp:TextBox ID="txtBuscarNacionalidad" runat="server" CssClass="form-control form-control-sm" Placeholder="Filtrar por nacionalidad..." />
                                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnBuscar_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="card-body p-0">
                        <asp:HiddenField ID="hfAutorId" runat="server" Value="" />
                        <asp:GridView ID="gvAutores" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-hover mb-0"
                            GridLines="None"
                            OnRowCommand="gvAutores_RowCommand"
                            DataKeyNames="AutorId"
                            AllowPaging="true"
                            PageSize="5"
                            OnPageIndexChanging="gvAutores_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="AutorId" HeaderText="ID" ItemStyle-CssClass="text-muted small" HeaderStyle-CssClass="text-muted small" />
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-CssClass="fw-medium" />
                                <asp:TemplateField HeaderText="Nacionalidad">
                                    <ItemTemplate>
                                        <span class="badge bg-secondary">
                                            <%# Eval("Nacionalidad") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditar" runat="server"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("AutorId") %>'
                                            CssClass="btn btn-outline-primary btn-sm me-1"
                                            CausesValidation="false">
                                           <i class="fa fa-pencil"></i> Editar
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnEliminar" runat="server"
                                            CssClass="btn btn-outline-danger btn-sm"
                                            CausesValidation="false"
                                            OnClientClick='<%# "abrirModalEliminar(" + Eval("AutorId") + "); return false;" %>'>
                                           <i class="fa fa-trash"></i> Eliminar
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pagination-container pt-3 pb-3" HorizontalAlign="Center" />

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
                    <p>Esta acción no se puede deshacer. El autor y sus datos relacionados serán eliminados permanentemente.</p>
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