<%@ Page Title="Registro" Language="VB" MasterPageFile="~/SiteUsers.Master" AutoEventWireup="true" CodeBehind="Register.aspx.vb" Inherits="Districell.Register" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <hgroup class="title">
        <h1><%: Page.Title %>.</h1>
        <h2>Utilice el formulario para crear un nuevo usuario.</h2>
    </hgroup>

    <asp:CreateUserWizard runat="server" ID="RegisterUser" ViewStateMode="Disabled" 
        OnCreatedUser="RegisterUser_CreatedUser" 
    CompleteSuccessText="Su cuenta fue creada exitosamente" 
    ContinueButtonText="Continuar" 
    DuplicateEmailErrorMessage="Por favor ingrese una dirección de email diferente." 
    DuplicateUserNameErrorMessage="Por favor ingrese un usuario diferente." 
    FinishCompleteButtonText="Terminar" FinishPreviousButtonText="Anterior" 
    InvalidAnswerErrorMessage="Por favor ingrese una pregunta de seguridad diferente." 
    InvalidEmailErrorMessage="Por favor ingrese una dirección de email válida." 
    InvalidPasswordErrorMessage="Mínima longitud de contraseña: {0}.  {1} caracteres no-alfanuméricos requeridos." 
    InvalidQuestionErrorMessage="Por favor ingrese una preguna de seguridad diferente" 
    StartNextButtonText="Siguiente" StepNextButtonText="Siguiente" 
    StepPreviousButtonText="Anterior" 
    UnknownErrorMessage="Su cuenta no fue creada. Por favor intente nuevamente.">
        <LayoutTemplate>
            <asp:PlaceHolder runat="server" ID="wizardStepPlaceholder" />
            <asp:PlaceHolder runat="server" ID="navigationPlaceholder" />
        </LayoutTemplate>
        <WizardSteps>
            <asp:CreateUserWizardStep runat="server" ID="RegisterUserWizardStep">
                <ContentTemplate>
                    <p class="message-info">
                        La contraseña debe tener un mínimo de <%: Membership.MinRequiredPasswordLength %> caracteres de longitud.
                    </p>

                    <p class="validation-summary-errors">
                        <asp:Literal runat="server" ID="ErrorMessage" />
                    </p>

                    <fieldset>
                        <legend>Formulario de Registro</legend>
                        <ol>
                            <li>
                                <asp:Label runat="server" AssociatedControlID="UserName">Nombre</asp:Label>
                                <asp:TextBox runat="server" ID="UserName" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="UserName"
                                    CssClass="field-validation-error" ErrorMessage="El nombre de usuario es obligatorio." />
                            </li>
                            <li>
                                <asp:Label runat="server" AssociatedControlID="Email">Dirección de email</asp:Label>
                                <asp:TextBox runat="server" ID="Email" TextMode="Email" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email"
                                    CssClass="field-validation-error" ErrorMessage="La dirección de email es obligatoria." />
                            </li>
                            <li>
                                <asp:Label runat="server" AssociatedControlID="Password">Contraseña</asp:Label>
                                <asp:TextBox runat="server" ID="Password" TextMode="Password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                                    CssClass="field-validation-error" ErrorMessage="La contraseña es obligatoria." />
                            </li>
                            <li>
                                <asp:Label runat="server" AssociatedControlID="ConfirmPassword">Confirmar contraseña</asp:Label>
                                <asp:TextBox runat="server" ID="ConfirmPassword" TextMode="Password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmPassword"
                                     CssClass="field-validation-error" Display="Dynamic" ErrorMessage="La confirmación de la contraseña es obligatoria." />
                                <asp:CompareValidator runat="server" ControlToCompare="Password" ControlToValidate="ConfirmPassword"
                                     CssClass="field-validation-error" Display="Dynamic" ErrorMessage="La contraseña y su confirmación no coinciden." />
                            </li>
                        </ol>
                        <asp:Button runat="server" CommandName="MoveNext" Text="Registrar" />
                    </fieldset>
                </ContentTemplate>
                <CustomNavigationTemplate />
            </asp:CreateUserWizardStep>
<asp:CompleteWizardStep runat="server"></asp:CompleteWizardStep>
        </WizardSteps>
    </asp:CreateUserWizard>
</asp:Content>