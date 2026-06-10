# E-commerce de Comida para Unity

Este projeto contém uma interface de usuário (UI) completa para um aplicativo de e-commerce de comida, desenvolvida usando o **Unity UI Toolkit** (UXML/USS).

## Estrutura de Pastas

- `Assets/UI/Layouts`: Contém os arquivos UXML para as páginas de Login, Cadastro e Principal.
- `Assets/UI/Styles`: Contém o arquivo USS com a estilização visual.
- `Assets/UI/Scripts`: Scripts C# para gerenciar a navegação e lógica da interface.

## Como Importar para o Unity

1. Copie a pasta `Assets/UI` para dentro da pasta `Assets` do seu projeto Unity (versão 2021.3 ou superior recomendada).
2. Na sua cena, crie um novo **GameObject** e adicione o componente **UIDocument**.
3. Adicione o script `UIManager.cs` ao mesmo GameObject.
4. No Inspector do `UIManager`:
   - Arraste `LoginPage.uxml` para o campo `Login Layout`.
   - Arraste `SignupPage.uxml` para o campo `Signup Layout`.
   - Arraste `MainPage.uxml` para o campo `Main Layout`.
5. Certifique-se de que o campo `Panel Settings` do `UIDocument` esteja configurado corretamente para a resolução desejada (ex: Mobile).

## Funcionalidades Incluídas

- **Login:** Campo de email, senha e navegação para cadastro.
- **Cadastro:** Campos de nome, email e senha.
- **Cardápio:** Lista de itens com imagem (placeholder), descrição e preço.
- **Carrinho Simulado:** Botões para adicionar itens que atualizam o valor total em tempo real.
- **Navegação:** Troca de telas fluida gerenciada via script.

## Customização

Você pode editar as cores e o layout alterando o arquivo `MainStyles.uss`. As imagens dos itens podem ser adicionadas à pasta `Assets/UI/Images` e referenciadas nos arquivos UXML.
