import axios from "axios";
import React, { useEffect, useRef, useState } from "react";

function App() {
  const [isRecording, setIsRecording] = useState(false);
  const [transcriptions, setTranscriptions] = useState([]); // Store transcription results
  const mediaStreamRef = useRef(null);
  const audioContextRef = useRef(null);
  const processorRef = useRef(null); // Store the processor reference
  const websocketRef = useRef(null);
  const statusRef = useRef("idle");

  const apiUrl = import.meta.env.VITE_API_URL;
  console.log("API: ", apiUrl);

  useEffect(() => {
    return () => {
      stopRecording(); // Clean up when the component unmounts
    };
  }, []);

  const startRecording = async () => {
    if (statusRef.current === "recording") {
      console.warn("Already recording!");
      return;
    }

    try {
      // Step 1: Get microphone access
      const mediaStream = await navigator.mediaDevices.getUserMedia({ audio: true });
      mediaStreamRef.current = mediaStream;

      // Step 2: Initialize AudioContext and process audio
      const audioContext = new (window.AudioContext || window.webkitAudioContext)();
      const source = audioContext.createMediaStreamSource(mediaStream);
      const processor = audioContext.createScriptProcessor(4096, 1, 1);

      processor.onaudioprocess = (event) => {
        console.log("onaudioprocess triggered.");

        if (statusRef.current !== "recording") {
          console.log("Not recording; skipping audio processing.");
          return;
        }

        if (ws.readyState === WebSocket.OPEN) {
          const audioData = event.inputBuffer.getChannelData(0); // Raw PCM data
          const int16Data = float32ToInt16(audioData); // Convert Float32 to Int16 PCM format
          console.log("Sending audio data to backend:", int16Data.length, "samples", int16Data); // Debug data and length
          ws.send(int16Data.buffer); // Send the audio chunk
        } else {
          console.log("WebSocket is not open (State:", ws.readyState, ")");
        }
      };


      audioContextRef.current = audioContext;
      processorRef.current = processor;

      // Step 3: Set up WebSocket connection to the backend
      const ws = new WebSocket("ws://" + apiUrl + "/transcribe");
      websocketRef.current = ws;

      ws.onopen = () => {
        console.log("WebSocket connected");
        setIsRecording(true);
        statusRef.current = "recording";
      };

      ws.onmessage = (event) => {
        // Display transcription results (UI updates)
        const response = JSON.parse(event.data);
        setTranscriptions((prevTranscriptions) => [...prevTranscriptions, response.transcript]);
        console.log("Transcription Result:", response.transcript); // Contains transcription result
      };

      ws.onerror = (err) => {
        console.error("WebSocket error:", err);
      };

      ws.onclose = () => {
        console.log("WebSocket closed");
        setIsRecording(false);
        statusRef.current = "idle";
      };

      // Step 4: Process audio and send to WebSocket
      processor.onaudioprocess = (event) => {
        if (statusRef.current !== "recording") return;

        // Ensure WebSocket is OPEN before sending data
        if (ws.readyState === WebSocket.OPEN) {
          const audioData = event.inputBuffer.getChannelData(0); // Raw PCM data
          const int16Data = float32ToInt16(audioData); // Convert Float32 to Int16 PCM format
          ws.send(int16Data.buffer); // Send audio data to backend WebSocket
        }
      };

      source.connect(processor);
      processor.connect(audioContext.destination); // Required connection for processor
      console.log("Recording started...");
    } catch (err) {
      console.error("Error accessing microphone", err);
    }
  };

  const stopRecording = () => {
    if (statusRef.current === "idle") return;

    // Stop the microphone stream
    mediaStreamRef.current.getTracks().forEach((track) => track.stop());
    mediaStreamRef.current = null;

    // Close WebSocket connection
    if (websocketRef.current) {
      websocketRef.current.close(); // Close WebSocket safely
      websocketRef.current = null;
    }

    // Disconnect AudioContext and processor
    if (processorRef.current) {
      processorRef.current.disconnect();
      processorRef.current.onaudioprocess = null; // Remove the event listener
      processorRef.current = null;
    }

    if (audioContextRef.current) {
      audioContextRef.current.close();
      audioContextRef.current = null;
    }

    setIsRecording(false);
    statusRef.current = "idle";
    console.log("Recording stopped.");
  };


  // Utility function: Converts Float32 audio data to PCM Int16 format
  const float32ToInt16 = (float32Array) => {
    const int16Array = new Int16Array(float32Array.length);
    for (let i = 0; i < float32Array.length; i++) {
      const s = Math.max(-1, Math.min(1, float32Array[i])); // Clamp to [-1, 1]
      int16Array[i] = s < 0 ? s * 0x8000 : s * 0x7FFF; // Convert to signed Int16
    }
    return int16Array;
  };

  const [selectedFile, setSelectedFile] = useState(null);
  const onFileChange = (event) => {
    setSelectedFile(event.target.files[0]);
  };

  const onFileUpload = () => {
    const formData = new FormData();
    formData.append(
      "myFile",
      selectedFile,
      selectedFile.name
    );
    console.log(selectedFile);

    var url = "http://" + apiUrl + "/api/uploadfile";
    console.log("API CALL:", url);
    axios.post(url, formData)
      .then((response) => {
        console.log("Response from server:", response.data);
        // Handle the response (e.g., show a success message to the user)
        // setTranscriptions((prevTranscriptions) => [...prevTranscriptions, response.data]);
        setTranscriptions(response.data);
      })
      .catch((error) => {
        console.error("Error uploading file:", error);
        alert("An error occurred while uploading the file.");
      });
  };

  const fileData = () => {
    if (selectedFile) {
      return (
        <div>
          <h2>File Details:</h2>
          <p>File Name: {selectedFile.name}</p>
          <p>File Type: {selectedFile.type}</p>
          <p>
            Last Modified: {selectedFile.lastModifiedDate.toDateString()}
          </p>
        </div>
      );
    } else {
      return (
        <div>
          <br />
          <h4>Choose before Pressing the Upload button</h4>
        </div>
      );
    }
  };


  return (
    <div style={{ padding: "20px", fontFamily: "Arial, sans-serif" }}>
      <h1>Real-Time Audio Transcription</h1>
      <button
        onClick={startRecording}
        disabled={isRecording}
        style={{
          padding: "10px 20px",
          margin: "10px",
          fontSize: "16px",
          backgroundColor: isRecording ? "#ccc" : "#28a745",
          color: "#fff",
          border: "none",
          borderRadius: "5px",
          cursor: isRecording ? "not-allowed" : "pointer",
        }}
      >
        Start Recording
      </button>
      <button
        onClick={stopRecording}
        disabled={!isRecording}
        style={{
          padding: "10px 20px",
          margin: "10px",
          fontSize: "16px",
          backgroundColor: !isRecording ? "#ccc" : "#dc3545",
          color: "#fff",
          border: "none",
          borderRadius: "5px",
          cursor: !isRecording ? "not-allowed" : "pointer",
        }}
      >
        Stop Recording
      </button>

      {transcriptions.length > 0 && (
        <div style={{ marginTop: "20px" }}>
          <h2>Transcriptions</h2>
          <ul style={{ listStyleType: "none", padding: 0 }}>
            {transcriptions.map((transcription, index) => (
              <li
                key={index}
                style={{
                  padding: "10px",
                  border: "1px solid #ddd",
                  borderRadius: "5px",
                  marginBottom: "5px",
                  backgroundColor: "#fff",
                }}
              >
                {transcription}
              </li>
            ))}
          </ul>
        </div>
      )}
      <hr />

      <div>
        <h3>Upload wav file</h3>
        <div>
          <input type="file" onChange={onFileChange} />
          <button onClick={onFileUpload}>Upload!</button>
        </div>
        {fileData()}
      </div>

    </div>
  );
}

export default App;