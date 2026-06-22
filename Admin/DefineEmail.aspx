<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="DefineEmail.aspx.vb" Inherits="Admin_DefineEmailDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />


            <div class="Svpanel mb-0">
                <!--
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblLegendtxt" runat="server" CssClass="newHeaderPagetxt" meta:resourcekey="lblLegendtxt"></asp:Label>
                    </div>
                </div>
                -->
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblserchtemp" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblserchtemp"></asp:Label>
                        <asp:TextBox ID="txtsearchTemplate" runat="server"  
                            TabIndex="1" CssClass="txtbox"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblSearchSender_ar" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblSearchSender_ar"></asp:Label>
                        <asp:TextBox ID="txtseacrhsender_Ar" runat="server"
                            CssClass="txtboxar" TabIndex="1"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblSearchSender_en" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblSearchSender_en"></asp:Label>
                        <asp:TextBox ID="txtsearchsender_en" runat="server"  
                            TabIndex="1" CssClass="txtbox"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblsearchfrom" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblsearchfrom"></asp:Label>
                        <asp:TextBox ID="txtsearchfrom" runat="server"  
                            CssClass="txtboxar" TabIndex="1"  ></asp:TextBox>
                    </div>
                     <div class="col-md-3">
                        <asp:Label ID="lblsearchcc" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblsearchcc"></asp:Label>
                        <asp:TextBox ID="txtserchcc" runat="server"  
                            TabIndex="1" CssClass="txtbox"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3">

                        <asp:Label ID="lblsuben" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblsuben"></asp:Label>
                        <asp:TextBox ID="txtsearchsub_ar" runat="server"  
                            CssClass="txtboxar" TabIndex="1"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblsubar" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblsubar"></asp:Label>
                        <asp:TextBox ID="txtserchsub_en" runat="server"  
                            CssClass="txtboxar" TabIndex="1"  ></asp:TextBox>
                    </div>
                    <div class="col-md-3 mar-30">
                        <asp:Label ID="lblstatus" runat="server" CssClass="normaltxt"
                            meta:resourcekey="lblstatus"></asp:Label>
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt"
                            TabIndex="1" meta:resourcekey="lblIsActiveResource1" />
                    </div>
                     <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                 <asp:Button ID="lnkAddNew" runat="server" SkinID="Add" text="<%$ Resources:Strings,Add %>"></asp:Button>
                            </li>
<%--                            <li>
                                <asp:Button ID="lnkDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
                            </li>--%>
                            <li>
                                <asp:Button ID="imgSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="imgClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                </div>
             
                
                
                 
               
                 </div>
            <!--
                <div class="row">
                  <div class="col-md-8">
                        <asp:Label ID="lblSearchResult" runat="server" Text="<%$ Resources:Strings,SearchCriteria %>" CssClass="newSearchCriteria"></asp:Label>
                    </div>
                    <div class="col-md-2 text-right">
                        <asp:Label ID="lblPageSize" runat="server" meta:resourcekey="lblPageSize" CssClass="newPageSize"></asp:Label>
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" TabIndex="1" CssClass="dropDwnPaging" Width="40px">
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
                <div class="row">
                  <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvMofa" runat="server" AllowPaging="True" AllowSorting="True" SelectedRowStyle-BackColor="GrayText" AutoGenerateColumns="False"
                            CssClass="mGrid" RowStyle-CssClass="raw" Visible="False" PageSize="10" Width="100%" meta:resourcekey="gvUsersResource1">
                                
                            <PagerStyle CssClass="pgr" />
                            <AlternatingRowStyle CssClass="alt" />
                            <Columns>
                                <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px" Visible="false">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkMofa" runat="server" Text=" " meta:resourcekey="chkUserResource1" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                            <tr>
                                                <td class="td-i1">
                                                    <asp:ImageButton ID="imgViewData" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/View.png" CssClass="Imagebtn"
                                                        ToolTip="<%$ Resources:Strings,imgView %>" OnClick="View_Click" onmouseover="this.src='../UserControls/img/View.png'" onmouseout="this.src='../UserControls/img/View.png'" />
                                                </td>
                                                <td class="td-i1">
                                                    <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn"
                                                        ToolTip="<%$ Resources:Strings,imgEdit %>" OnClick="Update_Click" onmouseover="this.src='../UserControls/img/edit.png'" onmouseout="this.src='../UserControls/img/edit.png'" />
                                                </td>
                                                <td class="td-i1">
                                                    <asp:ImageButton ID="imgDelete" Visible="false" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn"
                                                        ToolTip="<%$ Resources:Strings,ImgDel %>" OnClick="Delete_Click" onmouseover="this.src='../UserControls/img/deleten.png'" onmouseout="this.src='../UserControls/img/deleten.png'" />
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
                                <asp:TemplateField ItemStyle-CssClass="grdlblArabic" SortExpression="TemplateName" meta:resourcekey="GrdColumn1">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTemplate" runat="server" Text='<%# Bind("TemplateName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle CssClass="tableAlign" />
                                    <ItemStyle />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-CssClass="grdlblArabic" SortExpression="trtype" meta:resourcekey="GrdColumn2">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSenderName_EN" runat="server" Text='<%# Bind("trtype") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle CssClass="tableAlign" />
                                    <ItemStyle />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-CssClass="grdlblArabic" SortExpression="usfor" meta:resourcekey="GrdColumn3">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSenderName_Ar" runat="server" Text='<%# Bind("usfor") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle CssClass="tableAlign" />
                                    <ItemStyle />
                                </asp:TemplateField>
                                <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="Subject_En" meta:resourcekey="GrdColumn5">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubject_ar" runat="server" Text='<%# Bind("Subject_En") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle CssClass="tableAlign" />
                                    <ItemStyle />
                                </asp:TemplateField>
                                <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="Subject_ar" meta:resourcekey="GrdColumn4">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubject_en" runat="server" Text='<%# Bind("Subject_ar") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle CssClass="tableAlign" />
                                    <ItemStyle />
                                </asp:TemplateField>
                                <asp:TemplateField Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblID" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div> </div>
                </div>
                <script type="text/javascript">
                    function confirmDelete(gvName) {
                        var TargetBaseControl = null;
                        try {
                            //get target base control.
                            TargetBaseControl = document.getElementById(gvName);

                        }
                        catch (err) {
                            TargetBaseControl = null;
                        }

                        if (TargetBaseControl == null) {
                            alert('<%=GetGlobalResourceObject("Strings", "DeleteNone") %>');
                                 return false;
                             }

                             //get all the control of the type INPUT in the base control.
                             var Inputs = TargetBaseControl.getElementsByTagName("input");
                             var TargetChildControl = "chkMofa";
                             for (var n = 0; n < Inputs.length; ++n) {
                                 if (Inputs[n].type == 'checkbox' && Inputs[n].checked && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
                                     return confirm('<%=GetGlobalResourceObject("Strings", "DeleteConfirm") %>');
                                 }

                             }
                             alert('<%=GetGlobalResourceObject("Strings", "DeleteSelectOne") %>');
                             return false;
                         }
                </script>
         
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

