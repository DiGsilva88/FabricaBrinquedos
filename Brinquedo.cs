using System;
using System.Collections.Generic;
using System.Text;

namespace FabricaBrinquedos
{

    //classe abstrata que define o comportamneto
    // =====================================================
    // INTERFACE — contrato comum a todos os brinquedos
    // =====================================================
    // Todos os brinquedos DEVEM ter estes comportamentos
    // É a "estrutura comum" referida no enunciado
    public interface Brinquedo
    {
        void Mover();    // capacidade de se mover
        void EmitirSom();// capacidade de emitir som
    }
}