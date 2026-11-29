import { useEffect, useState } from 'react';
import Sidebar from '../components/Sidebar';
import AlterarSenha from '../components/AlterarSenha';
import '../Profile.css';

function Profile({ onLogout, token, handleFilterChange, type }) {
  const [oldNome, setOldNome] = useState('');
  const [numMedias, setNumMedias] = useState(0);
  const [mediaNota, setMediaNota] = useState(0);
  const [passChange, setPassChange] = useState(false);
  const [erro, setErro] = useState('');
  const [sucesso, setSucesso] = useState('');

  const handleClose = () =>{
    setPassChange(false);
  }

  const handleDelete = async (x) => {
    x.preventDefault();
    setErro('');
    setSucesso('');
    if (confirm(`Deseja mesmo apagar sua conta e toda a sua coleção? (Irrecuperável)`) == true) {
      try {
        const response = await fetch(`http://localhost:5062/User/`, {
          method: 'DELETE',
          headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + token
          },
        });
        if (response.ok) {
          setSucesso("Conta excluída");
          setTimeout(() => onLogout(), 1500)
        } else {
          const msg = await response.json();
          setErro(msg);
        }
      } catch (error) {
        setErro('Erro de conexão com o servidor');
      }
    }
  };

  useEffect(() => {
    const searchName = async () => {
      const link = `http://localhost:5062/User/me`;
      const response = await fetch(link, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer ' + token
        }
      });
      if (response.ok) {
        const userName = await response.text();
        setOldNome(userName);
      }

      try {
        let link = 'http://localhost:5062/MediaUser/user/';
        const response = await fetch(link, {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + token
          },
        });

        if (response.ok) {
          const medias = await response.json();
          const mediaNota = medias.length > 0
            ? (medias.reduce((acc, m) => acc + m.nota, 0) / medias.length).toFixed(1)
            : '0.0';
          setNumMedias(medias.length);
          setMediaNota(mediaNota);
        
        } else if (response.status === 401) {
          localStorage.removeItem('token');
          onLogout();
          return;
        }
      } catch (error) {
        setErro('Erro de conexão com o servidor.');
      }
    }

    searchName();
  }, [token]);

  return (
    <div className="dashboard">
      {passChange && <AlterarSenha token={token} onClose={handleClose}/>}
      <Sidebar onLogout={onLogout} currentType={type} onFilterChange={handleFilterChange} onSearch={false} onProfile={true} />
      <div className="main-content">
        <div className="profile-container">

          <div className="profile-header">
            <h1>Perfil</h1>
            <p className="profile-greeting">Olá, <strong>{oldNome}</strong>! Bem-vindo(a) de volta.</p>
            <p className="profile-subtitle">Seu acervo, suas histórias.</p>
          </div>

          <div className="profile-stats">
            <div className="profile-stat-card">
              <span className="profile-stat-label">Obras na Coleção</span>
              <span className="profile-stat-value">{numMedias}</span>
            </div>
            <div className="profile-stat-card">
              <span className="profile-stat-label">Nota Média</span>
              <span className="profile-stat-value">
                {mediaNota}<span className="profile-stat-accent">★</span>
              </span>
            </div>
          </div>

          <div className="profile-section-card">
            <div className="profile-section-info">
              <h2>Alterar Senha</h2>
              <p>Mantenha sua conta segura atualizando sua senha periodicamente.</p>
            </div>
            <button className="btn-secondary" onClick={() => setPassChange(true)}>Alterar Senha</button>
          </div>

          <div className="danger-zone">
            <div className="danger-zone-info">
              <h2>Zona de Perigo</h2>
              <p>Ao apagar sua conta, todas as suas obras, avaliações e opiniões serão removidas permanentemente. Esta ação não pode ser desfeita.</p>
            </div>
            <button className="btn-danger" onClick={handleDelete}>Apagar Conta</button>
          </div>
          {erro && <div className="erro-mensagem">{erro}</div>}
          {sucesso && <div className="sucesso-mensagem">{sucesso}</div>}

        </div>
      </div>
    </div>
  );
}

export default Profile;