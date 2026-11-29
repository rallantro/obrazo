import { useState, useEffect } from 'react';
import './AvaliarObra.css';

function AlterarSenha({ token, onClose }) {
  const [oldPass, setOldPass] = useState('');
  const [newPass, setNewPass] = useState('');
  const [erro, setErro] = useState('');
  const [sucesso, setSucesso] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErro('');
    setSucesso('');

    if (newPass == oldPass) {
      setErro("As senhas precisam ser diferentes!");
      return;
    }
    if (newPass.length < 6) {
      setErro("A senha precisa ter no mínimo 6 caracteres!");
      return;
    }
    if (!/\d/.test(newPass)) {
      setErro("A senha precisa ter no mínimo 1 número!");
      return;
    }

    try {
      const response = await fetch(`http://localhost:5062/User`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer ' + token
        },
        body: JSON.stringify({ OldPassword: oldPass, NewPassword: newPass })
      });
      const msg = await response.json();
      if (response.ok) {
        setSucesso(msg.detail);
        setTimeout(() => {
          onClose();
        }, 1000);
      } else {
        setErro(msg.detail);
      }
    } catch (error) {
      setErro('Erro de conexão com o servidor.');
    }
  };

  return (
    <div className="overlay" onClick={onClose}>
      <div className="modal-card" onClick={(e) => e.stopPropagation()}>
        <button className="modal-close" onClick={onClose}>×</button>
        <h2>Atualizar Senha</h2>
        <form onSubmit={handleSubmit}>
          <label>Insira sua <strong>Senha Antiga</strong></label>
          <input onChange={(e) => setOldPass(e.target.value)} type="password" value={oldPass} placeholder="Digite sua senha" required />
          <label>Insira sua <strong>Nova Senha</strong></label>
          <input onChange={(e) => setNewPass(e.target.value)} type="password" value={newPass} placeholder="Digite sua senha" required />
          <button type="submit" disabled={!!sucesso}>
            {sucesso ? 'Salvando...' : 'Atualizar'}
          </button>
          {erro && <div className="erro-mensagem">{erro}</div>}
          {sucesso && <div className="sucesso-mensagem">{sucesso}</div>}
        </form>
      </div>
    </div >
  );
}

export default AlterarSenha;