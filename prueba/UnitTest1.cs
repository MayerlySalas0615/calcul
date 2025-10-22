namespace prueba;

public class UnitTest1
{
    [Fact]
    public void sumar_2_mas_2_y_el_resultado_de_4()
    {
        //arrange
        int numero1 = 2;
        int numero2 = 2;
        
        //act
        int resultado = sumarnumeros();
        
        //assert
        Assert.Equal(4, resultado);
    }

    private int sumarnumeros()
    {
        throw new NotImplementedException();
    }
}