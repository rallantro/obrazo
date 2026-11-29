import '../Sidebar.css';
import { useNavigate } from 'react-router-dom';
import LogoIcon from './LogoIcon';



function Sidebar({ onLogout, onFilterChange, currentType, onSearch, onProfile }) {
  const navigate = useNavigate();

  const goToHome = () => {
    navigate('/'); 
  };

  const goToProfile = () =>{
    navigate('/profile');
  }

  return (
    <aside className="sidebar">
      <div className="logo" href="#">
        <LogoIcon/>
        <span className="logo-text">Obrazo</span>
      </div>
      <nav className="menu">
        <a to="/buscar" href="#" onClick={() => {goToHome()}} className={`menu-item ${!onSearch && !onProfile ? 'active' : ""}`}>Minha Coleção</a>
        <span className="menu-category">Categorias</span>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(9)} : () => onFilterChange(9)} className={`menu-item ${currentType === 9 && !onProfile ? 'active' : ''}`}>Todas</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(3)} : () => onFilterChange(3)} className={`menu-item ${currentType === 3 && !onProfile ? 'active' : ''}`}>Filme</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(1)} : () => onFilterChange(1)} className={`menu-item ${currentType === 1 && !onProfile ? 'active' : ''}`}>Série</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(0)} : () => onFilterChange(0)} className={`menu-item ${currentType === 0 && !onProfile ? 'active' : ''}`}>Livro</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(6)} : () => onFilterChange(6)} className={`menu-item ${currentType === 6 && !onProfile ? 'active' : ''}`}>Jogo</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(2)} : () => onFilterChange(2)} className={`menu-item ${currentType === 2 && !onProfile ? 'active' : ''}`}>Anime</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(4)} : () => onFilterChange(4)} className={`menu-item ${currentType === 4  && !onProfile ? 'active' : ''}`}>Mangá</a>
        <a href="#" onClick={onProfile ? () => {goToHome(), onFilterChange(5)} : () => onFilterChange(5)} className={`menu-item ${currentType === 5 && !onProfile ? 'active' : ''}`}>Desenho</a>
      </nav>
      <div className="menu-bottom">
        <a href="#" onClick={() => {goToProfile()}} className={`menu-item ${!onSearch && onProfile ? 'active' : ""}`}>Perfil</a>
        <a href="#" onClick={onLogout} className="menu-item logout"> Sair</a>
      </div>
    </aside>
  );
}

export default Sidebar;