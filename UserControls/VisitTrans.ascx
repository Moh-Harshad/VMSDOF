<%@ Control Language="VB" AutoEventWireup="false" CodeFile="VisitTrans.ascx.vb" Inherits="UserControls_VisitTrans" %>


<div class="row">
    <div class="col-md-12">
        <span class="heading_txt fa fa-exchange">
            <asp:Label ID="Label1" runat="server" meta:resourcekey="lblTransDiagram"></asp:Label></span>
    </div>
</div>

<div class="row">
    <div class="col-md-12">
        <div class="table-responsive">
            <asp:UpdatePanel ID="upTrans" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvTransLog" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        CssClass="mGrid" Width="100%" meta:resourcekey="gvTransLogResource1">
                        <AlternatingRowStyle CssClass="alt" />
                        <Columns>
                            <asp:TemplateField HeaderText="#" meta:resourcekey="TemplateFieldResource1">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField meta:resourcekey="gvStatusName" DataField="StatusName" SortExpression="StatusName" />
                            <asp:BoundField meta:resourcekey="gvActorName" DataField="ActorName" SortExpression="ActorName" />
                            <asp:BoundField meta:resourcekey="gvSysUserFullName" DataField="SysUserFullName" SortExpression="SysUserFullName" />
                            <asp:TemplateField meta:resourcekey="gvTransSysDateTime">
                                <ItemTemplate>
                                    <%#CDate(Eval("TransSysDateTime")).ToString("dd/MM/yyyy hh:mm tt")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField meta:resourcekey="gvComments" DataField="Comments" SortExpression="Comments" />
                        </Columns>
                        <PagerStyle CssClass="pgr" />
                        <RowStyle CssClass="raw" />
                        <SelectedRowStyle BackColor="GrayText" />
                    </asp:GridView>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="gvTransLog" 
                        EventName="PageIndexChanging" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>
</div>


<div class="row">
    <div class="col-md-12">
        <div class="table-responsive  repeater_area">
            <asp:Repeater ID="rpTransfer" runat="server">
                <ItemTemplate>
                    <div class="inlinenew">
                        <div class="repeat_table">
                            <div class="clear">
                            </div>
                            <div class="repeat_table_text">
                                <asp:Image ID="userPhoto" ImageUrl='<%# Eval("ProfImage") %>' runat="server" />
                                <span class="text-small10">
                                    <%#CDate(Eval("TransSysDateTime")).ToString("dd/MM/yyyy hh:mm tt")%></span><br />
                                <%#Eval("StatusName")%>
                                <br />
                                <%#Eval("SysUserFullName")%>
                            </div>
                        </div>
                        <div class="repeat_table_inline">
                            <div class="repeat_table_line">
                                </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</div>
