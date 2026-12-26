# Programming Studies

Coleção histórica de exercícios de programação em C# e Java, organizada por assunto principal. Os códigos originais foram preservados, inclusive suas limitações e exercícios em andamento.

## Índice e classificação

| Categoria | C# | Java | Total |
| --- | ---: | ---: | ---: |
| [Fundamentos](01-Fundamentals/) | 3 | 5 | 8 |
| [Estruturas condicionais](02-Conditional-Structures/) | 7 | 0 | 7 |
| [Estruturas de repetição](03-Loops/) | 9 | 0 | 9 |
| [Vetores e matrizes](04-Arrays-and-Matrices/) | 19 | 3 | 22 |
| [Programação orientada a objetos](05-OOP/) | 12 | 0 | 12 |
| [Coleções](06-Collections/) | 1 | 0 | 1 |
| **Total** | **51** | **8** | **59** |

## Como navegar e executar

- Dentro de cada categoria, os exercícios estão separados por linguagem (CSharp ou Java).
- C#: abra a solução .sln ou .slnx do exercício no Visual Studio. Os 50 arquivos .csproj usam .NET Framework 4.7.2; instale o SDK/targeting pack correspondente, se solicitado.
- Java: mantenha o caminho de pacote sob src e use uma IDE Java ou o JDK.
- Os nomes originais das pastas, arquivos, namespaces e classes foram mantidos para reduzir o risco de quebrar referências dos projetos.
- Não há uma solução única para todos os exercícios. Cada projeto permanece independente.

## Inventário completo dos exercícios

A classificação considera a estrutura realmente usada e o objetivo predominante; o uso de uma classe Program, de um import de coleções ou de uma validação em while não muda automaticamente a categoria.

### Fundamentos (8)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Problema_Idades](01-Fundamentals/CSharp/Problema_Idades/) | C# | Média da idade de duas pessoas; entrada, tipos e aritmética. | Rever a condição de validação: rejeita idades não negativas. |
| [Problema_Retangulo](01-Fundamentals/CSharp/Problema_Retangulo/) | C# | Área, perímetro e diagonal sem classes de domínio. | — |
| [Problema_Terreno](01-Fundamentals/CSharp/Problema_Terreno/) | C# | Área e preço de um terreno; operações e formatação. | — |
| [Problema_Exercicio1_subtracao](01-Fundamentals/Java/Problema_Exercicio1_subtracao/) | Java | Subtração de dois números reais; Scanner e tipos. | — |
| [Problema_Exercicio3_divisao](01-Fundamentals/Java/Problema_Exercicio3_divisao/) | Java | Divisão de dois números; laço de validação do divisor. | O while é uma proteção da operação aritmética. |
| [Problema_Exercicio5_Desconto](01-Fundamentals/Java/Problema_Exercicio5_Desconto/) | Java | Cálculo percentual do desconto e preço final. | — |
| [Problema_Exercicio7_EngordarEmagrecer](01-Fundamentals/Java/Problema_Exercicio7_EngordarEmagrecer/) | Java | Exercício aritmético de variação percentual de um valor. | — |
| [Problema_Exercicio8_PesoKgLibraArroba](01-Fundamentals/Java/Problema_Exercicio8_PesoKgLibraArroba/) | Java | Intenção de conversão de unidades; declaração interrompida. | INCOMPLETO — expressão de inicialização inacabada; não compila. |

### Estruturas condicionais (7)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Problema_Dardo](02-Conditional-Structures/CSharp/Problema_Dardo/) | C# | Comparação de três distâncias e seleção da maior. | Rever comparação da terceira distância com o máximo acumulado. |
| [Problema_Glicose](02-Conditional-Structures/CSharp/Problema_Glicose/) | C# | Exercício de seleção entre faixas numéricas por if/else. | Exercício didático histórico; não é ferramenta de diagnóstico. |
| [Problema_Lanchonete](02-Conditional-Structures/CSharp/Problema_Lanchonete/) | C# | Seleção do preço pelo código de um produto. | — |
| [Problema_Temperatura](02-Conditional-Structures/CSharp/Problema_Temperatura/) | C# | Escolha da direção de conversão e validação da escala. | — |
| [Problema_TempoDeJogo](02-Conditional-Structures/CSharp/Problema_TempoDeJogo/) | C# | Duração de um jogo com mudança de dia. | — |
| [Problema_TrocoVerificado](02-Conditional-Structures/CSharp/Problema_TrocoVerificado/) | C# | Decisões de pagamento insuficiente, exato ou superior. | — |
| [Problema_aumento](02-Conditional-Structures/CSharp/Problema_aumento/) | C# | Seleção de percentual por faixas salariais. | — |

### Estruturas de repetição (9)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Palindromo](03-Loops/CSharp/Palindromo/) | C# | Percorre caracteres ao contrário com for e compara as palavras. | Usa método auxiliar e strings; não cria um vetor explícito. |
| [Problema_Crescente](03-Loops/CSharp/Problema_Crescente/) | C# | Leitura repetida de pares até valores iguais. | — |
| [Problema_MediaIdades_While](03-Loops/CSharp/Problema_MediaIdades_While/) | C# | Projeto iniciado para média de idades com while. | INCOMPLETO — Main contém só comentário; ver também Programa_media-idades. |
| [Problema_combustivel](03-Loops/CSharp/Problema_combustivel/) | C# | Menu repetido até a opção de saída e contadores por combustível. | Também utiliza switch e try/catch. |
| [Problema_pares-consecutivos](03-Loops/CSharp/Problema_pares-consecutivos/) | C# | Repete entradas até zero e soma cinco pares em cada iteração. | — |
| [Problema_senha-fixa](03-Loops/CSharp/Problema_senha-fixa/) | C# | Laço de tentativa até uma senha didática fixa. | Não é um sistema real de autenticação. |
| [Problema_tabuada](03-Loops/CSharp/Problema_tabuada/) | C# | Gera uma sequência de multiplicações usando for. | — |
| [Problema_validacao-de-notas](03-Loops/CSharp/Problema_validacao-de-notas/) | C# | Repete a leitura até as notas serem válidas. | — |
| [Programa_media-idades](03-Loops/CSharp/Programa_media-idades/) | C# | Média de idades com quantidade indeterminada e sentinela negativa. | — |

### Vetores e matrizes (22)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Problema_Alturas](04-Arrays-and-Matrices/CSharp/Problema_Alturas/) | C# | Vetores paralelos de nomes, idades e alturas. | PARCIAL — calcula média, mas não imprime a porcentagem e nomes solicitados no enunciado. |
| [Problema_Aprovados](04-Arrays-and-Matrices/CSharp/Problema_Aprovados/) | C# | Vetores paralelos de nomes e notas; filtro de aprovados. | Rever validação do limite superior da segunda nota. |
| [Problema_Comerciante](04-Arrays-and-Matrices/CSharp/Problema_Comerciante/) | C# | Vetores de mercadorias, preços, lucros e agrupamento por faixa. | — |
| [Problema_MaiorEmenor](04-Arrays-and-Matrices/CSharp/Problema_MaiorEmenor/) | C# | Maior e menor elemento de uma matriz e suas posições. | — |
| [Problema_Negativos](04-Arrays-and-Matrices/CSharp/Problema_Negativos/) | C# | Leitura de vetor e filtragem dos números negativos. | — |
| [Problema_PrecoMedioComClassesE_vetores](04-Arrays-and-Matrices/CSharp/Problema_PrecoMedioComClassesE_vetores/) | C# | Vetor de objetos Produto, validação de propriedades e preço médio. | Também demonstra POO; classificado aqui pelo vetor de objetos. |
| [Problema_abaixo-da-media](04-Arrays-and-Matrices/CSharp/Problema_abaixo-da-media/) | C# | Média de vetor e filtragem de valores inferiores. | — |
| [Problema_cada-linha](04-Arrays-and-Matrices/CSharp/Problema_cada-linha/) | C# | Maior elemento de cada linha de uma matriz. | — |
| [Problema_dados-pessoas](04-Arrays-and-Matrices/CSharp/Problema_dados-pessoas/) | C# | Vetores paralelos de alturas e gênero; agregações Min/Max. | — |
| [Problema_diagonal-negativos](04-Arrays-and-Matrices/CSharp/Problema_diagonal-negativos/) | C# | Diagonal principal, contagem de negativos e impressão de matriz. | — |
| [Problema_maior-posicao](04-Arrays-and-Matrices/CSharp/Problema_maior-posicao/) | C# | Busca do maior elemento e índice de um vetor. | — |
| [Problema_mais-velho](04-Arrays-and-Matrices/CSharp/Problema_mais-velho/) | C# | Vetores de nomes e idades; busca da pessoa mais velha. | — |
| [Problema_media-pares](04-Arrays-and-Matrices/CSharp/Problema_media-pares/) | C# | Média dos elementos pares de um vetor. | — |
| [Problema_negativos-matriz](04-Arrays-and-Matrices/CSharp/Problema_negativos-matriz/) | C# | Filtra os elementos negativos em uma matriz. | — |
| [Problema_numeros-pares](04-Arrays-and-Matrices/CSharp/Problema_numeros-pares/) | C# | Preenche vetor, armazena pares em outro e conta resultados. | — |
| [Problema_soma-linhas](04-Arrays-and-Matrices/CSharp/Problema_soma-linhas/) | C# | Soma por linha de matriz e gera um vetor. | — |
| [Problema_soma-matrizes](04-Arrays-and-Matrices/CSharp/Problema_soma-matrizes/) | C# | Soma elemento a elemento de duas matrizes. | — |
| [Problema_soma-vetor](04-Arrays-and-Matrices/CSharp/Problema_soma-vetor/) | C# | Somatório e média de elementos de um vetor. | Rever média inteira, que descarta a fração. |
| [Problema_soma-vetores](04-Arrays-and-Matrices/CSharp/Problema_soma-vetores/) | C# | Soma dois vetores e gera um terceiro. | — |
| [Problema_Exercicio2_multiplicacao](04-Arrays-and-Matrices/Java/Problema_Exercicio2_multiplicacao/) | Java | Vetor de três números; leitura e produto por iteração. | — |
| [Problema_Exercicio4_MediaPonderada](04-Arrays-and-Matrices/Java/Problema_Exercicio4_MediaPonderada/) | Java | Vetor de notas, validação e média ponderada. | — |
| [Problema_Exercicio6_SalarioEcomissao](04-Arrays-and-Matrices/Java/Problema_Exercicio6_SalarioEcomissao/) | Java | Vetor de vendas, somatório e comissão. | Rever soma antes de validar cada venda. |

### Programação orientada a objetos (12)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Problema_AreaTriangulo_ComClasses](05-OOP/CSharp/Problema_AreaTriangulo_ComClasses/) | C# | Classe Triangulo, atributos e método de cálculo pela fórmula de Heron. | — |
| [Problema_Carros_ComClasses](05-OOP/CSharp/Problema_Carros_ComClasses/) | C# | Classe Carros, criação de objetos e comparação de ano. | — |
| [Problema_ContaBancaria_POO](05-OOP/CSharp/Problema_ContaBancaria_POO/) | C# | Encapsulamento, construtor, propriedades, depósito e saque. | — |
| [Problema_DadosFuncionarios_ComClasses](05-OOP/CSharp/Problema_DadosFuncionarios_ComClasses/) | C# | Classe Funcionarios, métodos de salário e sobrescrita de ToString. | — |
| [Problema_Largura-e-Altura_ComClasse](05-OOP/CSharp/Problema_Largura-e-Altura_ComClasse/) | C# | Classe Retangulo com métodos de área, perímetro e diagonal. | Variante orientada a objetos do exercício Problema_Retangulo. |
| [Problema_MaiorNota_This](05-OOP/CSharp/Problema_MaiorNota_This/) | C# | Classe Aluno, construtor, this e comparação entre objetos. | — |
| [Problema_MaisVelho_Classes](05-OOP/CSharp/Problema_MaisVelho_Classes/) | C# | Classe Pessoas, objetos e comparação de idades. | Variante orientada a objetos do exercício Problema_mais-velho. |
| [Problema_MediaSalario-ComClasses](05-OOP/CSharp/Problema_MediaSalario-ComClasses/) | C# | Classe Funcionarios, objetos e média salarial. | — |
| [Problema_NotaDosAlunos_ComClasses](05-OOP/CSharp/Problema_NotaDosAlunos_ComClasses/) | C# | Classe Aluno e métodos de soma, média e aprovação. | — |
| [Problema_ProdutosEmEstoque_GetSet](05-OOP/CSharp/Problema_ProdutosEmEstoque_GetSet/) | C# | Classe Produto, construtor, propriedades, encapsulamento e estoque. | — |
| [Problema_ProdutosEmEstoque_This](05-OOP/CSharp/Problema_ProdutosEmEstoque_This/) | C# | Projeto nomeado para estudo de this e estoque. | INCOMPLETO — Main vazio; ver variante GetSet. |
| [Problema_SistemSimplesEstacionamente_ComClasses](05-OOP/CSharp/Problema_SistemSimplesEstacionamente_ComClasses/) | C# | Solução iniciada para estacionamento com classes. | INCOMPLETO — existe apenas .sln, sem projeto ou código; classificação pelo nome. |

### Coleções (1)

| Exercício | Linguagem | Conteúdo principal | Observação |
| --- | --- | --- | --- |
| [Problema_Lista_Exercicio1](06-Collections/CSharp/Problema_Lista_Exercicio1/) | C# | List<string>, List<int> e List<double>; Add, Count, Contains e busca por ID. | A classe Funcionario é declarada, mas o programa utiliza listas paralelas em vez de List<Funcionario>. |

## Diagnóstico da organização

 - 59 pastas de exercícios; 58 arquivos de implementação (50 Program.cs e 8 .java), além de 50 arquivos AssemblyInfo.cs. Uma pasta contém somente uma solução vazia.
 - 664 arquivos regulares na entrada: 259 preservados byte a byte, 405 artefatos gerados dentro de bin/ e obj/ excluídos da cópia. Os arquivos .sln, .slnx, .csproj, App.config e AssemblyInfo.cs foram preservados.
 - Não foram encontrados arquivos de implementação idênticos byte a byte. Existem variantes pedagógicas de exercícios semelhantes, que foram preservadas.
 - Quatro exercícios claramente sem implementação completa (Main vazio, código interrompido ou solução vazia); Alturas é parcial em relação ao enunciado. As demais observações são exemplos de pontos de revisão identificados por leitura estática, não uma auditoria exaustiva de bugs.
 - Os exercícios envolvendo cálculos de peso ou faixas de glicose são exemplos históricos de programação; não constituem orientação de saúde.
 - Este pacote não contém histórico .git. É uma cópia reorganizada para revisão; para publicar a reestruturação mantendo o histórico do GitHub, faça as movimentações no repositório Git existente (por exemplo, com git mv), remova apenas os artefatos rastreados, revise o git status e crie um novo commit. Não substitua a pasta .git, não execute git init nem force push.
 - Não houve correções de código, atualização de framework ou compilação/execução de cada programa.
