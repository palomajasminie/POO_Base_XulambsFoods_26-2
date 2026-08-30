using System;


namespace XulambsFoods
{
    public class Pizza
    {
        #region atributos

        private const int MAX_INGREDIENTES = 8;
        private const double PRECO_BASE = 29d;
        private const double VALOR_POR_ADICIONAL = 5d;

        private int _quantIngredientes;
        private string _descricao;

        #endregion

        #region construtores

        public Pizza()
        {
            _descricao = "Pizza";
            _quantIngredientes = 0;
        }

        public Pizza(int adicionais)
        {
            _descricao = "Pizza";
            _quantIngredientes = 0;

            AdicionarIngredientes(adicionais);
        }

        #endregion

        #region métodos privados

        private double ValorAdicionais()
        {
            return _quantIngredientes * VALOR_POR_ADICIONAL;
        }

        private void ModificarDescricao()
        {
            _descricao = $"Pizza com {_quantIngredientes} adicionais";
        }

        private bool PodeAdicionar(int quantos)
        {
            return _quantIngredientes + quantos <= MAX_INGREDIENTES;
        }

        #endregion

        #region métodos públicos

        public double CalcularValorFinal()
        {
            return PRECO_BASE + ValorAdicionais();
        }

        public int AdicionarIngredientes(int quantos)
        {
            if (PodeAdicionar(quantos))
            {
                _quantIngredientes = _quantIngredientes + quantos;
                ModificarDescricao();
            }

            return _quantIngredientes;
        }

        public string GerarCupom()
        {
            return $"{_descricao} - R$ {CalcularValorFinal():F2}";
        }

        #endregion
    }
}