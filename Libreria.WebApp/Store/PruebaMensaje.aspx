<%@ Page Title="" Language="C#" MasterPageFile="~/Shared/TemplateBooks.Master" AutoEventWireup="true" CodeBehind="PruebaMensaje.aspx.cs" Inherits="Libreria.WebApp.Store.PruebaMensaje" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="upndlMensaje" runat="server">
        <ContentTemplate>
    <asp:Label ID="lblDebug" runat="server" CssClass="alert alert-danger d-block" Visible="false" />

                <div class="card shadow-sm mb-4">
                    <div class="card-header bg-dark text-white">
                        <h5 class="mb-0">Probar Mensaje</h5>
                    </div>
                    <div class="card-body">
                        <div class="row g-3">
                            <div class="col-md-5">
                                <label class="form-label small fw-bold">Nombre</label>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control js-nombre" placeholder="Ej. Gabriel" />
                                <small class="text-danger js-error-nombre d-none">El nombre es requerido</small>
                            </div>
                            <div class="col-md-5">
                                <label class="form-label small fw-bold">Edad</label>
                                <asp:TextBox ID="txtEdad" runat="server" CssClass="form-control js-edad" placeholder="Ej. 22" TextMode="Number"/>
                                <small class="text-danger js-error-edad d-none">La edad es requerida</small>
                            </div>
                            <div class="col-md-2 d-flex align-items-end">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar    " CssClass="btn btn-info w-100"
                                    OnClick="btnMensaje_click"/>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
