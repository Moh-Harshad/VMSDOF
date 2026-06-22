<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="DefineNationality.aspx.vb" Inherits="Admin_DefineNationality" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
                <div class="Svpanel mb-0">
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Label ID="Label1" runat="server" CssClass="normaltxt" meta:resourcekey="lblArabicNameResource1"></asp:Label>
                            <asp:TextBox ID="txtSearchArName" runat="server" CssClass="txtboxar"
                                TabIndex="1" TextMode="MultiLine"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label3" runat="server" CssClass="normaltxt" meta:resourcekey="lblEnglishNameResource1"></asp:Label>
                            <asp:TextBox ID="txtSearchNameEn" runat="server" TabIndex="1" CssClass="txtbox" TextMode="MultiLine"></asp:TextBox>
                        </div>
                        
                        <div class="col-md-3 mar-40">
                            <asp:Label ID="Label4" runat="server" Text=" ">&nbsp;</asp:Label>
                            <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt"
                                TabIndex="1" meta:resourcekey="lblIsActiveResource1" />
                        </div>
                        <div class="col-md-3 mar-40">
                            <asp:Label ID="Label6" runat="server" Text=" ">&nbsp;</asp:Label>
                            <asp:CheckBox ID="chk_Security" Text=" " runat="server" Checked="True" CssClass="Profiletitletxt"
                                TabIndex="1" meta:resourcekey="lblsecurity" />
                        </div>
                        <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                
                                
                                <asp:Button ID="lnkAddNew" runat="server" SkinID="Add" text="<%$ Resources:Strings,Add %>"></asp:Button>

                            </li>
                            <li>
                                <asp:Button ID="lnkDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />


                            </li>
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                    </div>
                 
                </div>
             
              <!--
                <div class="row" style="pading: 0;">
                    <div class="col-md-8">
                        <asp:Label ID="lblSearchResult" runat="server" Text="<%$ Resources:Strings,SearchCriteria %>"
                            CssClass="newSearchCriteria"></asp:Label>
                    </div>
                    <div class="col-md-2 text-right">
                        <asp:Label ID="lblPageSize" runat="server" meta:resourcekey="lblPageSize" CssClass="newPageSize"></asp:Label>
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" TabIndex="1"
                            CssClass="dropDwnPaging" Width="40px">
                            <asp:ListItem Value="5" Text="05"></asp:ListItem>
                            <asp:ListItem Value="10" Text="10"></asp:ListItem>
                            <asp:ListItem Value="15" Text="15" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="25" Text="25"></asp:ListItem>
                            <asp:ListItem Value="50" Text="50"></asp:ListItem>
                            <asp:ListItem Value="75" Text="75"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            -->
                <div class="">
                    <div class="">
                        <div class="table-responsive coloricon visit-table-block">
                            <asp:GridView ID="gvMofa" runat="server" AllowPaging="True" AllowSorting="True" SelectedRowStyle-BackColor="GrayText"
                                AutoGenerateColumns="False" CssClass="mGrid" RowStyle-CssClass="raw" Visible="False"
                                PageSize="10" Width="100%" meta:resourcekey="gvUsersResource1">
                                  
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <Columns>
                                    <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkMofa" Text=" " runat="server" meta:resourcekey="chkUserResource1" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                        <ItemTemplate>
                                            <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                                <tr>
                                                    <td class="td-i1">
                                                        <asp:ImageButton ID="imgViewData" runat="server" CausesValidation="False" TabIndex="1"
                                                            ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/View.png" CssClass="Imagebtn"
                                                            ToolTip="<%$ Resources:Strings,imgView %>" OnClick="View_Click" onmouseover="this.src='../UserControls/img/View.png'"
                                                            onmouseout="this.src='../UserControls/img/View.png'" />
                                                    </td>
                                                    <td class="td-i1">
                                                        <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1"
                                                            ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn"
                                                            ToolTip="<%$ Resources:Strings,imgEdit %>" OnClick="Update_Click" onmouseover="this.src='../UserControls/img/edit.png'"
                                                            onmouseout="this.src='../UserControls/img/edit.png'" />
                                                    </td>
                                                    <td class="td-i1">
                                                        <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1"
                                                            ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn"
                                                            ToolTip="<%$ Resources:Strings,ImgDel %>" OnClick="Delete_Click" onmouseover="this.src='../UserControls/img/deleten.png'"
                                                            onmouseout="this.src='../UserControls/img/deleten.png'" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="grdlblArabic" SortExpression="Desc_Ar" meta:resourcekey="GrdColumn1">
                                        <ItemTemplate>
                                            <asp:Label ID="lblARB_NAME" runat="server" Text='<%# Bind("Desc_Ar") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle CssClass="tableAlign" />
                                        <ItemStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="Desc_En" meta:resourcekey="GrdColumn2">
                                        <ItemTemplate>
                                            <asp:Label ID="lblENG_NAME" runat="server" Text='<%# Bind("Desc_En") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle CssClass="tableAlign" />
                                        <ItemStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="statusEn" meta:resourcekey="GrdColumn4">
                                        <ItemTemplate>
                                            <%--<%If SessionVariables.CultureInfo.Value = "ar-AE" Then%>--%>
                                            <asp:Label ID="lblstatusAr" runat="server" Text='<%# Bind("statusEn") %>'></asp:Label>
                                            <%-- <%End If%>	--%>
                                            <%--<% If SessionVariables.CultureInfo.Value = "en-US" Then%>
<asp:Label ID="lblstatusEn" runat="server" Text='<%# Bind("statusEn") %>'></asp:Label>
 <%End If%>	--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="Securitycheck"
                                        meta:resourcekey="GrdColumn5">
                                        <ItemTemplate>
                                            <asp:Label ID="lblENG_NAME1" runat="server" Text='<%# Bind("Securitycheck") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ControlStyle CssClass="tableAlign" />
                                        <ItemStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                            <asp:Label ID="lblID" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.ID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
         
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
