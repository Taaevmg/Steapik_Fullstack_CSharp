import './App.css';
import TableContact from './layout/TableContact/TableContact.jsx';
import TopTable from './layout/TopTable/main.jsx';
import React,{useState,useEffect} from 'react';
import FormContact from './layout/FormContact/FormContact.jsx';
import axios from 'axios';

const baseApiUrl=process.env.REACT_APP_API_URL;

function App() {
  const url = `${baseApiUrl}/contact`;
  useEffect(()=> {
      axios.get(url).then(
    res => setContact(res.data) 
  );
  },[]);


  const [contacts,setContact]= useState(
[
//{id:1, name: "Имя фамилия", email:"@gmail.ru"},
//{id:2, name: "Имя фамилия", email:"@gmail.ru"},
//{id:3, name: "Имя фамилия", email:"@gmail.ru"}
]
);

const[nextid,setNextid] = useState(4);
const addContact = (contactName,contactEmail) => {
  const item = {
    //id:nextid,
    name:contactName,
    email:contactEmail
  };
  const url = `${baseApiUrl}/contact`;
  axios.post(url,item)
  .then(() => {
  //setContact([...contacts,item]);
  //setNextid(id => id+1)
        axios.get(url).then(
    res =>{ setContact(res.data) 
})
});
  console.log(contacts);
  
}

const deleteContact =(id)=>{
  const url = `${baseApiUrl}/contact/${id}`;
  axios.delete(url);
  setContact(contacts.filter(item=>item.id !== id));
  
  
};

  return (

     <div>
              <div className="container mt-5">
            <div className="card">
            <div className="card-header">
                <div className="card-body">
                

                </div>
                  <div className='card-body'>
                    <TableContact 
                    contacts={contacts}
                    deleteContact={deleteContact}
                    />
                    <FormContact addContact={addContact}/>

                  </div>
            </div>
            </div>
        </div>
      
     
    </div>
  );
}

export default App;

