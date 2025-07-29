import React, { useEffect, useRef, useState } from "react";
import {
  Container,
  Typography,
  Box,
  Divider,
  Paper,
  Alert,
} from '@mui/material';
import { Headphones as HeadphonesIcon } from '@mui/icons-material';
import AudioRecorder from './components/AudioRecorder';
import TranscriptionList from './components/TranscriptionList';
import FileUpload from './components/FileUpload';

function App() {
  const [isRecording, setIsRecording] = useState(false);
  const [transcriptions, setTranscriptions] = useState([]);
  const [connectionError, setConnectionError] = useState(null);
  const mediaStreamRef = useRef(null);
  const audioContextRef = useRef(null);
  const processorRef = useRef(null);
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

    setConnectionError(null);

    try {
      // Step 1: Get microphone access
      const mediaStream = await navigator.mediaDevices.getUserMedia({ audio: true });
      mediaStreamRef.current = mediaStream;

      // Step 2: Initialize AudioContext and process audio
      const audioContext = new (window.AudioContext || window.webkitAudioContext)();
      const source = audioContext.createMediaStreamSource(mediaStream);
      const processor = audioContext.createScriptProcessor(4096, 1, 1);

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
        console.log("Transcription Result:", response.transcript);
      };

      ws.onerror = (err) => {
        console.error("WebSocket error:", err);
        setConnectionError("Failed to connect to transcription service");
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
          const audioData = event.inputBuffer.getChannelData(0);
          const int16Data = float32ToInt16(audioData);
          ws.send(int16Data.buffer);
        }
      };

      source.connect(processor);
      processor.connect(audioContext.destination);
      console.log("Recording started...");
    } catch (err) {
      console.error("Error accessing microphone", err);
      setConnectionError("Failed to access microphone. Please check permissions.");
    }
  };

  const stopRecording = () => {
    if (statusRef.current === "idle") return;

    // Stop the microphone stream
    if (mediaStreamRef.current) {
      mediaStreamRef.current.getTracks().forEach((track) => track.stop());
      mediaStreamRef.current = null;
    }

    // Close WebSocket connection
    if (websocketRef.current) {
      websocketRef.current.close();
      websocketRef.current = null;
    }

    // Disconnect AudioContext and processor
    if (processorRef.current) {
      processorRef.current.disconnect();
      processorRef.current.onaudioprocess = null;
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
      const s = Math.max(-1, Math.min(1, float32Array[i]));
      int16Array[i] = s < 0 ? s * 0x8000 : s * 0x7FFF;
    }
    return int16Array;
  };

  const handleTranscriptionsUpdate = (newTranscriptions) => {
    setTranscriptions(newTranscriptions);
  };

  return (
    <Container maxWidth="lg" sx={{ py: 4 }}>
      <Paper elevation={0} sx={{ p: 4, backgroundColor: 'background.default' }}>
        {/* Header */}
        <Box sx={{ textAlign: 'center', mb: 4 }}>
          <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', mb: 2 }}>
            <HeadphonesIcon sx={{ fontSize: 40, color: 'primary.main', mr: 1 }} />
            <Typography variant="h1" component="h1" color="primary.main">
              AI Audio Transcription
            </Typography>
          </Box>
          <Typography variant="h6" color="text.secondary">
            Real-time speech-to-text transcription and audio file processing
          </Typography>
        </Box>

        {/* Connection Error Alert */}
        {connectionError && (
          <Alert severity="error" sx={{ mb: 3 }} onClose={() => setConnectionError(null)}>
            {connectionError}
          </Alert>
        )}

        {/* Audio Recorder Section */}
        <Box sx={{ mb: 4 }}>
          <AudioRecorder
            isRecording={isRecording}
            onStartRecording={startRecording}
            onStopRecording={stopRecording}
          />
        </Box>

        {/* Transcriptions Display */}
        <Box sx={{ mb: 4 }}>
          <TranscriptionList transcriptions={transcriptions} />
        </Box>

        {/* Divider */}
        <Divider sx={{ my: 4 }}>
          <Typography variant="body2" color="text.secondary">
            OR
          </Typography>
        </Divider>

        {/* File Upload Section */}
        <Box sx={{ mb: 4 }}>
          <FileUpload
            onTranscriptionsUpdate={handleTranscriptionsUpdate}
            apiUrl={apiUrl}
          />
        </Box>
      </Paper>
    </Container>
  );
}

export default App;